using back.models;
using back.Dto;

namespace back.Repository;

public interface IFunkoRepository
{
    Task<Funko?> GetByIdAsync(int id);
    Task<(IEnumerable<Funko> Items, int TotalCount)> GetAllAsync(FilterDto filter);    
    Task<Funko> CreateAsync(Funko funko);
    Task<Funko?> UpdateAsync(int id, Funko funko);
    Task<Funko?> DeleteAsync(int id);
}