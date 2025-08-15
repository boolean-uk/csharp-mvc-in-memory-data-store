using exercise.wwwapi.Data;
using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.wwwapi.Repositories;

public class Repository(DataContext db) : IRepository
{
    public async Task<List<Product>> GetAsync()
    {
        return await db.Products.ToListAsync();
    }

    public async Task<List<Product>> GetProductsInCategoryAsync(string category)
    {
        return await db.Products.Where(p => p.Category.Equals(category)).ToListAsync();
    }

    public async Task<Product> AddAsync(Product entity)
    {
        await db.Products.AddAsync(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await db.Products.FindAsync(id);
    }

    public async Task<Product?> DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);

        if (product == null) return null;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return product;
    }
}