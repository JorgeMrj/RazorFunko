using back.Dto;
using back.service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Pages.Funkos;

public class CreateModel : PageModel
{
    private readonly IFunkoService _funkoService;
    private readonly ILogger<CreateModel> _logger;
    private readonly IWebHostEnvironment _environment;

    public CreateModel(IFunkoService funkoService, ILogger<CreateModel> logger, IWebHostEnvironment environment)
    {
        _funkoService = funkoService;
        _logger = logger;
        _environment = environment;
    }

    [BindProperty]
    public FunkoInputModel Funko { get; set; } = new();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(IFormFile? ImageFile)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            string imagenPath = "https://via.placeholder.com/300/667eea/ffffff?text=Funko";
            
            // Si hay un archivo de imagen, lo guardamos
            if (ImageFile != null && ImageFile.Length > 0)
            {
                _logger.LogInformation("Procesando imagen: {FileName}, Tamaño: {Size} bytes", 
                    ImageFile.FileName, ImageFile.Length);
                
                // Validar tamaño (máx 5MB)
                if (ImageFile.Length > 5242880)
                {
                    ModelState.AddModelError(string.Empty, "La imagen no puede superar los 5MB");
                    return Page();
                }
                
                // Validar tipo de archivo
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(string.Empty, "Solo se permiten imágenes JPG, PNG, GIF o WEBP");
                    return Page();
                }
                
                // Generar nombre único para el archivo
                var fileName = $"{Guid.NewGuid()}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "funkos");
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                // Asegurarse de que la carpeta existe
                Directory.CreateDirectory(uploadsFolder);
                
                // Guardar el archivo
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                
                imagenPath = $"/uploads/funkos/{fileName}";
                _logger.LogInformation("Imagen guardada exitosamente en: {Path}", imagenPath);
            }
            
            // Crear el DTO con los datos del formulario
            var dto = new FunkoPostPutRequestDto
            {
                Nombre = Funko.Nombre,
                Precio = Funko.Precio,
                Categoria = Funko.Categoria,
                Imagen = imagenPath
            };

            _logger.LogInformation("Creando funko: Nombre={Nombre}, Precio={Precio}, Categoria={Categoria}",
                dto.Nombre, dto.Precio, dto.Categoria);

            var result = await _funkoService.CreateAsync(dto);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Funko creado exitosamente: {Id} - {Nombre}", result.Value.Id, result.Value.Nombre);
                TempData["SuccessMessage"] = $"¡Funko '{Funko.Nombre}' creado exitosamente!";
                return RedirectToPage("/Index");
            }
            else
            {
                _logger.LogError("Error al crear funko: {Error}", result.Error);
                ModelState.AddModelError(string.Empty, $"Error: {result.Error}");
                return Page();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al crear funko");
            ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el Funko. Por favor, intenta de nuevo.");
            return Page();
        }
    }

    public class FunkoInputModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 10000, ErrorMessage = "El precio debe estar entre 0.01 y 10000")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Categoria { get; set; } = string.Empty;
    }
}
