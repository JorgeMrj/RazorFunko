using back.Dto;
using CSharpFunctionalExtensions;

namespace back.service;

public interface IFunkoService
{
    Task<Result<FunkoResponseDto, FunkoError>>  GetByIdAsync(int id);
    Task<Result<PageResponse<FunkoResponseDto>, FunkoError>> GetAllAsync(FilterDto filter);
    Task<Result<FunkoResponseDto, FunkoError>> CreateAsync(FunkoPostPutRequestDto dto);
    Task<Result<FunkoResponseDto, FunkoError>> UpdateAsync(int id, FunkoPostPutRequestDto dto);
    Task<Result<FunkoResponseDto, FunkoError>> PatchAsync(int id, FunkoPatchRequestDto dto);

    Task<Result<FunkoResponseDto, FunkoError>>DeleteAsync(int id);
}