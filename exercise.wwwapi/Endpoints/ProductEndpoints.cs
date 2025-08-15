using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace exercise.wwwapi.Endpoints
{
    public static class ProductEndpoints
    {
        public static void ConfigureProducts(this WebApplication app) {
            var products = app.MapGroup("products");

            products.MapGet("", GetProducts);
            products.MapGet("/{id}", GetProduct);
            products.MapPost("/", CreateProduct);
            products.MapPut("/{id}", UpdateProduct);
            products.MapDelete("/{id}", DeleteProduct);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] //price must be integer
        public static async Task<IResult> CreateProduct(IRepository repository, ProductPost model)
        {
            var products = await repository.GetAsync("");
            if (products.Any(product => product.Name == model.Name)) return TypedResults.BadRequest("Product with provided name already exists.");

            Product entity = new Product();
            entity.Name = model.Name;
            entity.Category = model.Category;
            entity.Price = model.Price;

            var results = await repository.AddAsync(entity);
            string link = $"https://localhost:7188/{entity.Id}";
            return results == null ? TypedResults.NotFound() : TypedResults.Created(link, results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProducts(IRepository repository, [FromQuery] string category="")
        {
            var results = await repository.GetAsync(category);

            return results.Count() == 0 ? TypedResults.NotFound("No products of the provided category were found.") : TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> GetProduct(IRepository repository, int id)
        {
            var results = await repository.GetByIdAsync(id);
            return results == null ? TypedResults.NotFound() : TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Price must be an integer, something else was provided. 
        [ProducesResponseType(StatusCodes.Status404NotFound)] 

        public static async Task<IResult> UpdateProduct(IRepository repository, int id, ProductPut model)
        {
            var products = await repository.GetAsync("");
            var product = products.Where(product => product.Name == model.Name).First();

            if (product != null)
            {
                if (id == product.Id)
                {

                }else return TypedResults.BadRequest("Product with provided name already exists.");
            }

            var entity = new Product();
            if (model.Category != null) entity.Category = model.Category;
            if (model.Name != null) entity.Name = model.Name;
            if (model.Price != null) entity.Price = model.Price.Value;
            var results = await repository.UpdateAsync(id, entity);
            return results == null ? TypedResults.NotFound() : TypedResults.Ok(results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public static async Task<IResult> DeleteProduct(IRepository repository, int id)
        {

            var results = await repository.DeleteAsync(id);
            return results == null ? TypedResults.NotFound("Product not found.") : TypedResults.Ok(results);
        }
    }
}
