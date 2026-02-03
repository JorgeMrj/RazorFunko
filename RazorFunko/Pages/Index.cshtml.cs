using back.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages;

public class IndexModel : PageModel
{
    private readonly back.service.IFunkoService _funkoService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(back.service.IFunkoService funkoService, ILogger<IndexModel> logger)
    {
        _funkoService = funkoService;
        _logger = logger;
    }

    public IEnumerable<FunkoResponseDto> Funkos { get; set; } = Enumerable.Empty<FunkoResponseDto>();
    
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public int PageSize { get; set; } = 10;

    [BindProperty(SupportsGet = true)]
    public string? Nombre { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 0;

    public async Task OnGetAsync()
    {
        try
        {
            _logger.LogInformation("Cargando página de inicio. Filtro nombre: {Nombre}, Página: {PageNumber}", Nombre, PageNumber);
            var filter = new FilterDto(Nombre, null, null, PageNumber, PageSize, "id", "desc"); // Ordenar por ID descendente para ver los nuevos primero

            var result = await _funkoService.GetAllAsync(filter);

            if (result.IsSuccess)
            {
                Funkos = result.Value.Items;
                TotalItems = result.Value.TotalCount;
                CurrentPage = result.Value.Page;
                TotalPages = (int)Math.Ceiling(TotalItems / (double)PageSize);
                
                _logger.LogInformation("Funkos cargados correctamente. Total: {Count}, Página: {Page}/{TotalPages}", 
                    TotalItems, CurrentPage + 1, TotalPages);
            }
            else
            {
                _logger.LogError("Error al cargar funkos: {Error}", result.Error);
                Funkos = Enumerable.Empty<FunkoResponseDto>();
                TotalItems = 0;
                TotalPages = 0;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al cargar funkos");
            Funkos = Enumerable.Empty<FunkoResponseDto>();
            TotalItems = 0;
            TotalPages = 0;
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        // Verificar que el usuario es Admin
        if (!User.IsInRole("Admin"))
        {
            _logger.LogWarning("Usuario sin permisos intentó eliminar Funko con id: {Id}", id);
            TempData["ErrorMessage"] = "No tienes permisos para eliminar Funkos";
            return RedirectToPage("/AccessDenied");
        }
        
        _logger.LogInformation("Intentando eliminar Funko con id: {Id}", id);
        
        var result = await _funkoService.DeleteAsync(id);

        if (result.IsSuccess)
        {
            _logger.LogInformation("Funko eliminado exitosamente: {Nombre}", result.Value.Nombre);
            TempData["DeleteMessage"] = $"Funko '{result.Value.Nombre}' eliminado correctamente";
            return RedirectToPage();
        }
        else
        {
            _logger.LogWarning("No se pudo eliminar el Funko con id: {Id}", id);
            TempData["ErrorMessage"] = "No se pudo eliminar el Funko";
            return RedirectToPage();
        }
    }
}