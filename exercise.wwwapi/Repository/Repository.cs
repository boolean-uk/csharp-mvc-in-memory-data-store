using exercise.wwwapi.Data;
using exercise.wwwapi.Models;
using Microsoft.EntityFrameworkCore;

namespace exercise.wwwapi.Repository
{
    public class Repository : IRepository
    {
        private DataContext _db;
        public Repository(DataContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAllAsync(string? category)
        {
            // category code
            if (category == null)
            {
                return await _db.Products.ToListAsync();
            }
            else
            {
                return await _db.Products.Where(p => p.Category == category).ToListAsync(); 
            }
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Products.FindAsync(id);
        }

        public async Task<Product> AddAsync(Product entity)
        {
            await _db.Products.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        // Check this
        public async Task<Product> UpdateAsync(int id, Product model)
        {
            var entity = await _db.Products.FindAsync(id);
            await _db.SaveChangesAsync();
            return model;
        }

        public async Task<Product> DeleteAsync(int id)
        {
            var entity = await _db.Products.FindAsync(id);
            _db.Products.Remove(entity);

            await _db.SaveChangesAsync();
            return entity;
        }
    }
}
