﻿using back.Dto;
using back.service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Pages.Funkos;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly IFunkoService _funkoService;
    private readonly ILogger<EditModel> _logger;
    private readonly IWebHostEnvironment _environment;

    public EditModel(IFunkoService funkoService, ILogger<EditModel> logger, IWebHostEnvironment environment)
    {
        _funkoService = funkoService;
        _logger = logger;
        _environment = environment;
    }

    [BindProperty]
    public FunkoInputModel Funko { get; set; } = new();

    public string CurrentImage { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        _logger.LogInformation("Cargando página de edición para Funko con id: {Id}", id);
        
        var result = await _funkoService.GetByIdAsync(id);

        if (result.IsSuccess)
        {
            var funko = result.Value;
            Funko = new FunkoInputModel
            {
                Id = funko.Id,
                Nombre = funko.Nombre,
                Precio = funko.Precio,
                Categoria = funko.Categoria
            };
            CurrentImage = funko.Imagen;
            
            _logger.LogInformation("Funko cargado para edición: {Nombre}", funko.Nombre);
            return Page();
        }
        else
        {
            _logger.LogWarning("Funko no encontrado con id: {Id}. Error: {Error}", id, result.Error);
            TempData["ErrorMessage"] = $"No se encontró el Funko con ID {id}";
            return RedirectToPage("/Index");
        }
    }

    public async Task<IActionResult> OnPostAsync(int id, IFormFile? ImageFile)
    {
        if (!ModelState.IsValid)
        {
            // Necesitamos recargar la imagen actual si hay errores de validación
            var currentResult = await _funkoService.GetByIdAsync(id);
            if (currentResult.IsSuccess)
            {
                CurrentImage = currentResult.Value.Imagen;
            }
            return Page();
        }

        try
        {
            // Primero obtenemos el Funko actual para conservar la imagen si no se cambia
            var currentResult = await _funkoService.GetByIdAsync(id);
            if (!currentResult.IsSuccess)
            {
                _logger.LogWarning("Funko no encontrado con id: {Id}", id);
                TempData["ErrorMessage"] = "No se encontró el Funko para actualizar";
                return RedirectToPage("/Index");
            }

            string imagenPath = currentResult.Value.Imagen;
            
            // Si hay un archivo de imagen, lo guardamos
            if (ImageFile != null && ImageFile.Length > 0)
            {
                _logger.LogInformation("Procesando nueva imagen: {FileName}, Tamaño: {Size} bytes", 
                    ImageFile.FileName, ImageFile.Length);
                
                // Validar tamaño (máx 5MB)
                if (ImageFile.Length > 5242880)
                {
                    ModelState.AddModelError(string.Empty, "La imagen no puede superar los 5MB");
                    CurrentImage = imagenPath;
                    return Page();
                }
                
                // Validar tipo de archivo
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(string.Empty, "Solo se permiten imágenes JPG, PNG, GIF o WEBP");
                    CurrentImage = imagenPath;
                    return Page();
                }
                
                // Eliminar la imagen anterior si existe y no es la imagen por defecto
                if (!string.IsNullOrEmpty(imagenPath) && 
                    !imagenPath.Contains("placeholder") && 
                    imagenPath.StartsWith("/uploads/"))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, imagenPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        try
                        {
                            System.IO.File.Delete(oldFilePath);
                            _logger.LogInformation("Imagen anterior eliminada: {Path}", oldFilePath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "No se pudo eliminar la imagen anterior: {Path}", oldFilePath);
                        }
                    }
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
                _logger.LogInformation("Nueva imagen guardada exitosamente en: {Path}", imagenPath);
            }
            
            // Crear el DTO con los datos actualizados
            var dto = new FunkoPostPutRequestDto
            {
                Nombre = Funko.Nombre,
                Precio = Funko.Precio,
                Categoria = Funko.Categoria,
                Imagen = imagenPath
            };

            _logger.LogInformation("Actualizando funko {Id}: Nombre={Nombre}, Precio={Precio}, Categoria={Categoria}",
                id, dto.Nombre, dto.Precio, dto.Categoria);

            var result = await _funkoService.UpdateAsync(id, dto);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Funko actualizado exitosamente: {Id} - {Nombre}", result.Value.Id, result.Value.Nombre);
                TempData["SuccessMessage"] = $"¡Funko '{Funko.Nombre}' actualizado exitosamente!";
                return RedirectToPage("/Funkos/Details", new { id });
            }
            else
            {
                _logger.LogError("Error al actualizar funko: {Error}", result.Error);
                ModelState.AddModelError(string.Empty, $"Error: {result.Error}");
                CurrentImage = imagenPath;
                return Page();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al actualizar funko");
            ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el Funko. Por favor, intenta de nuevo.");
            
            // Recargar la imagen actual
            var currentResult = await _funkoService.GetByIdAsync(id);
            if (currentResult.IsSuccess)
            {
                CurrentImage = currentResult.Value.Imagen;
            }
            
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
        
        _logger.LogInformation("Intentando eliminar Funko con id: {Id} desde página de edición", id);
        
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

    public class FunkoInputModel
    {
        public long Id { get; set; }
        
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
