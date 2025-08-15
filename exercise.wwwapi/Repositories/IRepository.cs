using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;

namespace exercise.wwwapi.Repositories;

public interface IRepository
{
    Task<List<Product>> GetAsync();
    Task<List<Product>> GetProductsInCategoryAsync(string category);
    Task<Product> AddAsync(Product entity);
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> DeleteAsync(int id);
}