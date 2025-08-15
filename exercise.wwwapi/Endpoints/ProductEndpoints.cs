using System.Text.Json;
using exercise.wwwapi.DTOs;
using exercise.wwwapi.Models;
using exercise.wwwapi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace exercise.wwwapi.Endpoints;

public static class ProductEndpoints
{
    public static void ConfigureProductEndpoints(this WebApplication app)
    {
        var products = app.MapGroup("products");

        products.MapGet("/", GetAllProducts);
        products.MapGet("/{category}", GetProductsByCategory);
        products.MapGet("/{id:int}", GetProduct);
        products.MapDelete("/{id:int}", DeleteProduct);
        products.MapPost("/", CreateProduct).Accepts<NewProductDto>("application/json");
        products.MapPost("/{id:int}", UpdateProduct).Accepts<UpdateProductDto>("application/json");
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    public static async Task<IResult> GetAllProducts(IRepository repository)
    {
        var results = await repository.GetAsync();
        return TypedResults.Ok(results);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public static async Task<IResult> GetProduct(IRepository repository, int id)
    {
        var product = await repository.GetByIdAsync(id);

        if (product == null) return TypedResults.NotFound(id);

        return TypedResults.Ok(product);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    public static async Task<IResult> GetProductsByCategory(IRepository repository, string category)
    {
        var product = await repository.GetProductsInCategoryAsync(category);
        return TypedResults.Ok(product);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public static async Task<IResult> DeleteProduct(IRepository repository, int id)
    {
        var product = await repository.DeleteAsync(id);

        if (product == null) return TypedResults.NotFound(id);

        return TypedResults.Ok(product);
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public static async Task<IResult> CreateProduct(IRepository repository, HttpRequest request)
    {
        try
        {
            // Try to parse
            var model = await request.ReadFromJsonAsync<NewProductDto>();
            if (model is null) return Results.BadRequest("Could not parse request!");

            // Create entity
            var entity = new Product
            {
                Name = model.Name,
                Category = model.Category,
                Price = model.Price
            };

            // Add entity
            await repository.AddAsync(entity);
            return TypedResults.Created($"http://localhost:5057/bands/{entity.Id}", entity);
        }
        catch (JsonException)
        {
            return Results.BadRequest($"Price must be a number, something else was provided!");
        }
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public static async Task<IResult> UpdateProduct(IRepository repository, HttpRequest request, int id)
    {
        try
        {
            // Try to parse
            var model = await request.ReadFromJsonAsync<UpdateProductDto>();
            if (model is null) return Results.BadRequest("Could not parse request!");

            // Try to find target
            var target = await repository.GetByIdAsync(id);
            if (target == null) return TypedResults.NotFound(id);

            // Try to update target
            if (model.Name != null) target.Name = model.Name;
            if (model.Category != null) target.Category = model.Category;
            if (model.Price != null) target.Price = model.Price.Value;

            // Return OK
            return TypedResults.Ok(target);
        }
        catch (JsonException)
        {
            return Results.BadRequest($"Price must be a number, something else was provided!");
        }
    }
}