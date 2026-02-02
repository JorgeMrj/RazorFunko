using back.models;
using back.service;
using back.Dto;
using back.Mapper;
using back.Repository;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Caching.Memory;

namespace back.Service;

public class FunkoService(
    IMemoryCache cache,
    IFunkoRepository repository,
    ICategoriaRepository categoryRepository,
    ILogger<FunkoService> logger)
    : IFunkoService
{

    private const string CacheKeyPrefix = "Funko_";
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);

    public async Task<Result<FunkoResponseDto, FunkoError>> GetByIdAsync(int id)
    {
        logger.LogDebug("Buscando Funko con id: {Id}", id);
        var cacheKey = CacheKeyPrefix + id;

        // Intentar obtener del caché
        if (cache.TryGetValue(cacheKey, out Funko? cachedFunko))
        {
            if (cachedFunko != null)
            {
                logger.LogDebug("Funko con id {Id} encontrado en caché", id);
                return cachedFunko.ToDto();
            }
        }

        var funko = await repository.GetByIdAsync(id);
        if (funko == null)
        {
            logger.LogWarning("Funko con id {Id} no encontrado en la base de datos", id);
            return Result.Failure<FunkoResponseDto, FunkoError>(
                new FunkoNotFoundError($"No se encontró el Funko con id: {id}."));
        }

        // Guardar en caché
        cache.Set(cacheKey, funko, _cacheDuration);
        logger.LogDebug("Funko con id {Id} obtenido de BD y almacenado en caché", id);
        return funko.ToDto();
    }

    public async Task<Result<PageResponse<FunkoResponseDto>, FunkoError>> GetAllAsync(FilterDto filter)
    {
        logger.LogDebug(
            "Obteniendo listado de Funkos con filtros - Nombre: {Nombre}, Categoria: {Categoria}, MaxPrecio: {MaxPrecio}",
            filter.Nombre, filter.Categoria, filter.MaxPrecio);

        var (funkos, totalCount) = await repository.GetAllAsync(filter);
        var response = funkos.Select(it => it.ToDto()).ToList();

        var page = new PageResponse<FunkoResponseDto>
        {
            Items = response,
            TotalCount = totalCount,
            Page = filter.Page,
            Size = filter.Size
        };

        logger.LogInformation("Listado de Funkos obtenido, total encontrado: {Total}, página: {Page}", totalCount,
            filter.Page);
        return Result.Success<PageResponse<FunkoResponseDto>, FunkoError>(page);
    }

    public async Task<Result<FunkoResponseDto, FunkoError>> CreateAsync(FunkoPostPutRequestDto dto)
    {
        logger.LogInformation("Creando nuevo Funko: {Nombre}, Categoria: {Categoria}, Precio: {Precio}",
            dto.Nombre, dto.Categoria, dto.Precio);

        var foundCategory = await categoryRepository.GetByNameAsync(dto.Categoria);
        if (foundCategory == null)
        {
            logger.LogWarning("Intento de crear Funko con categoría inexistente: {Categoria}", dto.Categoria);
            return Result.Failure<FunkoResponseDto, FunkoError>(
                new FunkoConflictError($"La categoría: {dto.Categoria} no existe."));
        }

        var funkoModel = dto.ToModel();

        // Asignarmos el CategoryId obtenido de la búsqueda
        // Para establecer la relación de FK correctamente
        funkoModel.CategoriaId = foundCategory.Id;
        funkoModel.Categoria = foundCategory;

        var savedFunko = await repository.CreateAsync(funkoModel);
        logger.LogInformation("Funko creado exitosamente con id: {Id}, Nombre: {Nombre}", savedFunko.Id,
            savedFunko.Nombre);

        return savedFunko.ToDto();
    }

    public async Task<Result<FunkoResponseDto, FunkoError>> UpdateAsync(int id, FunkoPostPutRequestDto dto)
    {
        logger.LogInformation("Actualizando Funko con id: {Id}, Nombre: {Nombre}, Categoria: {Categoria}",
            id, dto.Nombre, dto.Categoria);

        var foundCategory = await categoryRepository.GetByNameAsync(dto.Categoria);
        if (foundCategory == null)
        {
            logger.LogWarning("Intento de actualizar Funko id {Id} con categoría inexistente: {Categoria}", id,
                dto.Categoria);
            return Result.Failure<FunkoResponseDto, FunkoError>(
                new FunkoConflictError($"La categoría: {dto.Categoria} no existe."));
        }

        var funkoToUpdate = dto.ToModel();
        funkoToUpdate.Id = id;

        // Asignarmos el CategoryId obtenido de la búsqueda
        // Para establecer la relación de FK correctamente
        funkoToUpdate.CategoriaId = foundCategory.Id;


        var updatedFunko = await repository.UpdateAsync(id, funkoToUpdate);

        if (updatedFunko == null)
        {
            logger.LogWarning("Funko con id {Id} no encontrado para actualizar", id);
            return Result.Failure<FunkoResponseDto, FunkoError>(
                new FunkoNotFoundError($"No se encontró el Funko con id: {id}."));
        }

        logger.LogInformation("Funko id {Id} actualizado exitosamente", id);
        
        cache.Remove(CacheKeyPrefix + id);
        return updatedFunko.ToDto();
    }

    public async Task<Result<FunkoResponseDto, FunkoError>> PatchAsync(int id, FunkoPatchRequestDto dto)
    {
        logger.LogInformation("Aplicando PATCH a Funko id: {Id}", id);

        var foundFunko = await repository.GetByIdAsync(id);
        if (foundFunko == null)
        {
            logger.LogWarning("Funko con id {Id} no encontrado para aplicar PATCH", id);
            return Result.Failure<FunkoResponseDto, FunkoError>(new FunkoNotFoundError($"Funko {id} no encontrado"));
        }

        if (dto.Nombre != null)
        {
            foundFunko.Nombre = dto.Nombre;
        }

        if (dto.Precio != null)
        {
            foundFunko.Precio = (double)dto.Precio;
        }

        if (dto.Categoria != null)
        {
            var foundCategory = await categoryRepository.GetByNameAsync(dto.Categoria);
            if (foundCategory == null)
            {
                logger.LogWarning("Intento de PATCH con categoría inexistente: {Categoria}", dto.Categoria);
                return Result.Failure<FunkoResponseDto, FunkoError>(
                    new FunkoConflictError($"La categoría: {dto.Categoria} no existe."));
            }

            // Asignarmos el CategoryId obtenido de la búsqueda
            // Para establecer la relación de FK correctamente
            foundFunko.Categoria = foundCategory;
            foundFunko.CategoriaId = foundCategory.Id;
        }

        if (dto.Imagen != null)
        {
            foundFunko.Imagen = dto.Imagen;
        }

        await repository.UpdateAsync(id, foundFunko);
        logger.LogInformation("PATCH aplicado exitosamente a Funko id {Id}", id);
        
        cache.Remove(CacheKeyPrefix + id);
        return foundFunko.ToDto();
    }

    public async Task<Result<FunkoResponseDto, FunkoError>> DeleteAsync(int id)
    {
        logger.LogInformation("Eliminando Funko con id: {Id}", id);
        var deletedFunko = await repository.DeleteAsync(id);

        if (deletedFunko == null)
        {
            logger.LogWarning("Funko con id {Id} no encontrado para eliminar", id);
            return Result.Failure<FunkoResponseDto, FunkoError>(
                new FunkoNotFoundError($"No se encontró el Funko con id: {id}."));
        }

        logger.LogInformation("Funko id {Id} eliminado exitosamente de la BD", id);
        
        cache.Remove(CacheKeyPrefix + id);
        return deletedFunko.ToDto();
    }
    
}
    
    