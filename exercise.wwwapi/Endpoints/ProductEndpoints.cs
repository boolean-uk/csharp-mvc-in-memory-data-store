using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace exercise.wwwapi.Endpoints
{
    public static class ProductEndpoints
    {
        public static void ConfigureProducts(this WebApplication app)
        {
            var products = app.MapGroup("products");

            products.MapGet("/", GetProducts);
            products.MapGet("/{id}", GetProductById);
            products.MapPost("/", AddProduct);
            products.MapPut("/{id}", UpdateProduct);
            products.MapDelete("/{id}", DeleteProduct);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProducts(IRepository repository, [FromQuery] string? category)
        {
            var results = await repository.GetAllAsync(category);
            if (category != null && results.Count == 0) return TypedResults.NotFound(new { message = "No products of the provided category were found." });
            return TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProductById(IRepository repository, int id)
        {
            var item = await repository.GetByIdAsync(id);
            if (item == null) return TypedResults.NotFound(new { message = "Product not found." });
            return TypedResults.Ok(item);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public static async Task<IResult> AddProduct(IRepository repository, ProductPost model)
        {
            var items = await repository.GetAllAsync(null);
            foreach (var item in items)
            {
                if (item.Name == model.Name) return TypedResults.BadRequest(new { message = "Product with provided name already exists." });
            }

            Product entity = new Product();
            entity.Name = model.Name;
            entity.Category = model.Category;
            entity.Price = model.Price;
            var results = await repository.AddAsync(entity);

            return TypedResults.Created($"https://localhost:7239/products/{entity.Id}", entity);

            // Do not return id:
            //return TypedResults.Created($"https://localhost:7239/products/{entity.Id}", new { name = model.Name, category = model.Category, price = model.Price });
        }

        // Check this
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> UpdateProduct(IRepository repository, int id, ProductPut model)
        {
            var entity = await repository.GetByIdAsync(id);
            if (entity == null) return TypedResults.NotFound(new { message = "Product not found." });

            var items = await repository.GetAllAsync(null);
            foreach (var item in items)
            {
                if (item.Name == model.Name) return TypedResults.BadRequest(new { message = "Product with provided name already exists." });
            }

            if (model.Name != null) entity.Name = model.Name;
            if (model.Category != null) entity.Category = model.Category;
            if (model.Price != null) entity.Price = model.Price.Value;

            await repository.UpdateAsync(id, entity);

            return TypedResults.Created($"https://localhost:7239/products/{entity.Id}", entity);

            // Do not return id:
            //return TypedResults.Created($"https://localhost:7239/products/{entity.Id}", new { name = model.Name, category = model.Category, price = model.Price });

        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> DeleteProduct(IRepository repository, int id)
        {
            var entity = await repository.GetByIdAsync(id);
            if (entity == null) return TypedResults.NotFound(new { message = "Not found." });
            return TypedResults.Ok(await repository.DeleteAsync(id));
        }
    }
}
