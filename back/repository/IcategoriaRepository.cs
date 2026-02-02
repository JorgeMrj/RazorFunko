using back.Models;

namespace back.Repository;

public interface ICategoriaRepository
{
    Task<Categoria?> GetByNameAsync(string name);
    Task<Categoria?> GetByIdAsync(int id);
    Task<List<Categoria>> GetAllAsync();
    Task<Categoria> CreateAsync(Categoria category);
    Task<Categoria?> UpdateAsync(int id, Categoria category);
    Task<Categoria?> DeleteAsync(int id);
}