using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;

namespace exercise.wwwapi.Repository
{
    public interface IRepository
    {
        Task<List<Product>> GetAsync();
        Task<Product> GetAsyncProductById(int id);
        Task<Product> AddSync(Product product);
        Task<Product> UpdateAsync(Product entity, ProductPut model);
        Task<Product> DeleteAsync(int id);


    }
}
