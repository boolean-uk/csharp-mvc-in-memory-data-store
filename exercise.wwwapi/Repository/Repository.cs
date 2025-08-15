
using exercise.wwwapi.Data;
using exercise.wwwapi.Model;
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
        public async Task<List<Product>> GetAsync()
        {
            return await _db.Products.ToListAsync();
        }

        public async Task<Product> AddAsync(Product model)
        {
            await _db.AddAsync(model);
            await _db.SaveChangesAsync();
            return model;
        }

        public async Task<Product> DeleteAsync(int id)
        {
            var target = await _db.Products.FindAsync(id);
            _db.Products.Remove(target);
            await _db.SaveChangesAsync();
            return target;
        }


        public async Task<Product> GetByIdAsync(int id)
        {
            return await _db.Products.FindAsync(id);
        }



        public async Task<Product> UpdateAsync(int id, Product model)
        {
            var target = await _db.Products.FindAsync(id);
            target = model;
            await _db.SaveChangesAsync();
            return model;

        }
    }
}
