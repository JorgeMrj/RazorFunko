using back.Dto;
using CSharpFunctionalExtensions;

namespace back.service;

public interface ICategoriaService
{
    Task<Result<CategoriaResponseDto, FunkoError>> GetByIdAsync(int id);
    Task<List<CategoriaResponseDto>> GetAllAsync();
    Task<Result<CategoriaResponseDto, FunkoError>> CreateAsync(CategoriaPostPutRequestDto dto);
    Task<Result<CategoriaResponseDto, FunkoError>> UpdateAsync(int id, CategoriaPostPutRequestDto dto);
    Task<Result<CategoriaResponseDto, FunkoError>> DeleteAsync(int id);
}