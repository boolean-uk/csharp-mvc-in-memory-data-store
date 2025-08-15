using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Http;
using System.Runtime.CompilerServices;

namespace exercise.wwwapi.Endpoints
{
    public static class ProductEndpoints
    {
        public static void ConfigureProductsEndpoints(this WebApplication app)
        {
            var products = app.MapGroup("products");

            products.MapGet("/", GetProducts);
            products.MapGet("/{id}", GetProductById);
            products.MapPost("/", AddProduct);
            products.MapPut("/{id}", UpdateProduct);
            products.MapDelete("/{id}", DeleteProduct);
        }

        public static async Task<IResult> DeleteProduct(IRepository repository, int id)
        {
            var entity = await repository.DeleteAsync(id);
            return entity is not null ? TypedResults.Ok(entity) : TypedResults.NotFound();
        }

        public static async Task<IResult> GetProductById(IRepository repository, int id)
        {
            var item = await repository.GetAsyncProductById(id);
            return item == null ? TypedResults.NotFound(new { Error = "No product found!" }) : TypedResults.Ok(item);
        }

        public static async Task<IResult> GetProducts(IRepository repository)
        {
            var results = await repository.GetAsync();
            return results is not [] ? TypedResults.Ok(results) : TypedResults.NotFound();
        }

        public static async Task<IResult> AddProduct(IRepository repository, ProductPost model)
        {
            if (model.Price is not int) { return TypedResults.BadRequest(new { Error = "Price must be int, something else provided" }); }
            Product entity = new Product();
            entity.Name = model.Name;
            entity.category = model.Category;
            entity.price = model.Price.Value;
            var results = await repository.AddSync(entity);

            return TypedResults.Created($"https://localhost:7188/products/{entity.Id}", new { ProductName = model.Name, Category = model.Category, Price = model.Price });
        }

        public static async Task<IResult> UpdateProduct(IRepository repository, int id, ProductPut model)
        {
            var entity = await repository.GetAsyncProductById(id);
            if (entity == null) { return TypedResults.NotFound(); }
            else if (model.Price is not int  ) { return TypedResults.BadRequest(new {Error = "Price must be int, something else provided"}); }

            var results = await repository.UpdateAsync(entity, model);

            return TypedResults.Ok(entity);
        }
    }
}
