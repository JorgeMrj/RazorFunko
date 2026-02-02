﻿using back.models;
using back.Models;
using back.Dto;

namespace back.Mapper;

public static class FunkoMapper
{
    public static Funko ToModel(this FunkoPostPutRequestDto dto)
    {
        return new Funko
        {
            Nombre = dto.Nombre,
            Precio = dto.Precio,
            Imagen = dto.Imagen ?? "default.png"
        };
    }
    
    public static FunkoResponseDto ToDto(this Funko funko)
    {
        return new FunkoResponseDto
        {
            Id = funko.Id,
            Nombre = funko.Nombre,
            Categoria = funko.Categoria?.Nombre ?? "Sin categoría",
            Precio = funko.Precio,
            Imagen = funko.Imagen
        };
    }

    public static CategoriaResponseDto ToDto(this Categoria category)
    {
        return new CategoriaResponseDto()
        {
            Id = category.Id.ToString(),
            Nombre = category.Nombre
        };
    }

    public static Categoria ToModel(this CategoriaPostPutRequestDto dto)
    {
        return new Categoria
        {
            Nombre = dto.Nombre,
        };
    }
}