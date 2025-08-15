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
        public async Task<List<Product>> GetAsync(string category)
        {
            if (category == "") return await _db.Product.ToListAsync();
            return await _db.Product.Where(product => product.Category == category).ToListAsync();
        }
        public async Task<Product> AddAsync(Product entity)
        {
            await _db.Product.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<Product> DeleteAsync(int id)
        {
            var target = await _db.Product.FindAsync(id);
            _db.Product.Remove(target);
            await _db.SaveChangesAsync();
            return target;

        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Product.FindAsync(id);
        }

        public async Task<Product> UpdateAsync(int id, Product model)
        {
            var target = await _db.Product.FindAsync(id);
            target.Price = model.Price;
            target.Name = model.Name;
            target.Category = model.Category;

            await _db.SaveChangesAsync();
            return target;

        }
    }
}
