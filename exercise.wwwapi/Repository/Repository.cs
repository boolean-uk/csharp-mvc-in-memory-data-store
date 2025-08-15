using exercise.wwwapi.Data;
using exercise.wwwapi.DTOs;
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

        public async Task<Product> AddSync(Product entity)
        {
            //if (_db.)
            await _db.Products.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }
        public async Task<Product> GetAsyncProductById(int id)
        {
            return await _db.Products.FindAsync(id);
        }

        public async Task<List<Product>> GetAsync()
        {
            return await _db.Products.ToListAsync();
        }

        public async Task<Product> UpdateAsync(Product entity, ProductPut model)
        {
            if (model.Name != null) entity.Name = model.Name;
            if (model.Category != null) entity.category = model.Category;
            if (model.Price != null) entity.price = model.Price.Value;
            await _db.SaveChangesAsync();
            return entity;


        }
        public async Task<Product> DeleteAsync(int id)
        {
            var target = await _db.Products.FindAsync(id);
            if (target == null)
            {
                return target;
            }
            _db.Products.Remove(target);
            await _db.SaveChangesAsync();
            return target;
        }
    }
}
