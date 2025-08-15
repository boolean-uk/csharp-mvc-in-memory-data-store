using exercise.wwwapi.Data;
using exercise.wwwapi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;

namespace exercise.wwwapi.Repository
{
    public class InMemoryRepository : IRepository
    {

        private DataContext _db;

        public InMemoryRepository(DataContext db)
        {
            _db = db;
        }

        public async Task<Product> AddAsync(Product model)
        {
            await _db.Products.AddAsync(model);
            await _db.SaveChangesAsync();
            return model;
        }

        public async Task<Product> DeleteAsync(int id)
        {
            var target = await _db.Products.FindAsync(id);
            if(target is null) { return null; }
            _db.Products.Remove(target);
            await _db.SaveChangesAsync();
            return target;
        }

        public async Task<List<Product>> GetAsync()
        {
            return await _db.Products.ToListAsync();
        }

        public async Task<List<Product>> GetByCategoryAsync(string category)
        {
            List<Product> list = await _db.Products.Where(p => p.Category == category).ToListAsync();
            if(list.Count == 0) { return null; }
            return list;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Products.FindAsync(id);
        }

        public async Task<Product?> GetByNameAsync(string name)
        {
            Product? result = await _db.Products.Where(p => p.Name == name).FirstOrDefaultAsync();
            return result;
        }
    }
}
