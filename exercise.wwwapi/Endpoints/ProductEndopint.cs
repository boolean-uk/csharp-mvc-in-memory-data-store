using exercise.wwwapi.DTOs;
using exercise.wwwapi.Model;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace exercise.wwwapi.Endpoints
{
    public static class ProductEndopint
    {
        public static void ConfigureProductEndpoints(this WebApplication app)
        {
            var products = app.MapGroup("products");

            products.MapGet("/", GetProducts);
            products.MapGet("/{id}", GetProductById);
            products.MapPost("/", AddProduct);
            products.MapDelete("/{id}", Delete);
            products.MapPut("/{id}", Update);

        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        public static async Task<IResult> GetProducts(IRepository repository, string? category)
        {

            var results = await repository.GetAsync(category);
            if (results == null && category is not null) return TypedResults.NotFound(new { Error = $"No product in category {category} Found!" });
            return TypedResults.Ok(results);

        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProductById(IRepository repository, int id)
        {
            var item = await repository.GetByIdAsync(id);
            if (item == null) return TypedResults.NotFound(new { Error = "No product Found!" });
            return TypedResults.Ok(item);
        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public static async Task<IResult> AddProduct(IRepository repository, ProductPost model)
        {
            Product entity = new Product();
            entity.Name = model.Name;
            entity.Category = model.Category;
            entity.Price = model.Price;

            await repository.AddAsync(entity);
            return TypedResults.Created($"https://localhost:7188/products/{entity.Id}",new { ProductName =model.Name, ProductCategory = model.Category, ProductPrice=model.Price });

        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> Delete(IRepository repository, int id)
        {
            var entity = await repository.DeleteAsync(id);
            return entity is not null ? TypedResults.Ok(entity) : TypedResults.NotFound(new { Error = "Product not found"});

        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> Update(IRepository repository, int id, ProductPut model)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
            {
                return TypedResults.NotFound(new { Error = "Product not found" });
                
            }

            if (model.Name != null) entity.Name = model.Name;
            if (model.Category != null) entity.Category = model.Category;
            if (model.Price != null) entity.Price = model.Price.Value;

            await repository.UpdateAsync(id, entity);

            return TypedResults.Ok(entity);

        }


    }
}
