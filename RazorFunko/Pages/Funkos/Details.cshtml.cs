﻿using back.Dto;
using back.service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages.Funkos;

public class DetailsModel : PageModel
{
    private readonly IFunkoService _funkoService;
    private readonly ILogger<DetailsModel> _logger;

    public DetailsModel(IFunkoService funkoService, ILogger<DetailsModel> logger)
    {
        _funkoService = funkoService;
        _logger = logger;
    }

    public FunkoResponseDto? Funko { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        _logger.LogInformation("Obteniendo detalles del Funko con id: {Id}", id);
        
        var result = await _funkoService.GetByIdAsync(id);

        if (result.IsSuccess)
        {
            Funko = result.Value;
            _logger.LogInformation("Funko encontrado: {Nombre}", Funko.Nombre);
            return Page();
        }
        else
        {
            _logger.LogWarning("Funko no encontrado con id: {Id}. Error: {Error}", id, result.Error);
            ErrorMessage = $"No se encontró el Funko con ID {id}";
            return Page();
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
            return RedirectToPage("/Index");
        }
        else
        {
            _logger.LogWarning("No se pudo eliminar el Funko con id: {Id}", id);
            TempData["ErrorMessage"] = "No se pudo eliminar el Funko";
            return RedirectToPage("/Index");
        }
    }
}
