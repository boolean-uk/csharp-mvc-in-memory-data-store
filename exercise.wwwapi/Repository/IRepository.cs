using exercise.wwwapi.Models;

namespace exercise.wwwapi.Repository
{
    public interface IRepository
    {
        Task<List<Product>> GetAsync();
        Task<Product> AddAsync(Product model);
        Task<Product> GetByIdAsync(int id);
        Task<Product> GetByNameAsync(string name);

        Task<List<Product>> GetByCategoryAsync(string category);
        Task<Product> DeleteAsync(int id);

    }
}
