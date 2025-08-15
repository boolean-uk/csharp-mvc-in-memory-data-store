using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Reflection;

namespace exercise.wwwapi.Endpoints
{
    public static class ProductEndpoints
    {
        public static void ConfigureProduct(this WebApplication app)
        {
            var products = app.MapGroup("products");

            products.MapGet("/all", GetProducts);
            products.MapGet("/all/{category}", GetProductsByCategory);
            products.MapGet("/{id}", GetProductById);
            products.MapPost("/", AddProduct); 
            products.MapDelete("/{id}", DeleteProduct);
            products.MapPut("/{id}", UpdateProduct);

        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProductById(IRepository repository, int id)
        {
            var item = await repository.GetByIdAsync(id);
            if (item == null) return TypedResults.NotFound(new { Error = "Product not found" });
            return TypedResults.Ok(item);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetProducts(IRepository repository)
        {
            var results = await repository.GetAsync();
            return TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProductsByCategory(IRepository repository, string category)
        {
            var results = await repository.GetByCategoryAsync(category);
            if(results is null)
            {
                return TypedResults.Problem(detail: "not found", statusCode: 404, title: "No products of the provided category were found.");
            }
            return TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public static async Task<IResult> AddProduct(IRepository repository, ProductPost model)
        {
           
            var existingProduct = await repository.GetByNameAsync(model.Name);
            if(existingProduct is not default(Product))
            {
                return TypedResults.Problem(detail: "not found", statusCode: 404, title: "Products with provided name already exists."); 
            }

            Product entity = new Product();
            entity.Name = model.Name;
            entity.Category = model.Category;
            entity.Price = model.Price;
            var results = await repository.AddAsync(entity);

            return TypedResults.Created($"https://localhost:7188/products/{entity.Id}", new { ProductName = model.Price, ProductCategory = model.Category, Price = model.Price });
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> DeleteProduct(IRepository repository, int id)
        {
            var entity = await repository.DeleteAsync(id);
            return entity is not null ? TypedResults.Ok(entity) : TypedResults.Problem(detail: "Not found.", statusCode: 404, title: "Product not found");

        }
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> UpdateProduct(IRepository repository, int id, ProductPut model)
        {
            var entity = await repository.GetByIdAsync(id);

            if(entity is null)
            {
                return TypedResults.Problem(
                    detail: "Not found,",
                    statusCode: 404,
                    title: "Product not found");
            }

            if (model.Name != null) entity.Name = model.Name;
            if (model.Category != null) entity.Category = model.Category;
            if (model.Price != null) entity.Price = (int)model.Price;

            return TypedResults.Created($"https://localhost:7188/products/{entity.Id}", entity);

        }
    }
}
