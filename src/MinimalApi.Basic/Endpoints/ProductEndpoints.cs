using MinimalApi.Basic.Domain.Dtos;
using MinimalApi.Basic.Services.Interfaces;

namespace MinimalApi.Basic.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("api/products").WithTags("Products");

        // GET ALL
        products.MapGet("/", GetAllProducts);

        // GET BY ID
        products.MapGet("/{id:int}", GetProductById);

        // POST
        products.MapPost("/", CreateProduct);

        // PUT
        products.MapPut("/{id:int}", UpdateProduct);

        // DELETE
        products.MapDelete("/{id:int}", DeleteProduct);
    }

    private static async Task<IResult> GetAllProducts(IProductService productService)
    {
        try
        {
            var products = await productService.GetAllProducts();
            return Results.Ok(products);
        }
        catch (Exception ex)
        {
            return Results.Problem(detail: ex.Message);
        }
    }

    private static async Task<IResult> GetProductById(int id, IProductService productService)
    {
        try
        {
            var product = await productService.GetProductById(id);
            if (product == null)
            {
                return Results.NotFound(new { error = "Producto no encontrdo" });
            }
            return Results.Ok(product);
        }
        catch (Exception ex)
        {
            return Results.Problem(detail: ex.Message);
        }
    }

    private static async Task<IResult> CreateProduct(
        ProductDto product,
        IProductService productService
    )
    {
        try
        {
            await productService.CreateProduct(product);
            return Results.Ok(new { message = "Producto creado exitosamente" });
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.Problem(detail: ex.Message);
        }
    }

    private static async Task<IResult> UpdateProduct(
        int id,
        ProductDto product,
        IProductService productService
    )
    {
        try
        {
            await productService.UpdateProduct(id, product);
            return Results.Ok(new { message = "Producto actualizado exitosamente" });
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.Problem(detail: ex.Message);
        }
    }

    private static async Task<IResult> DeleteProduct(int id, IProductService productService)
    {
        try
        {
            await productService.DeleteProduct(id);
            return Results.Ok(new { message = "Producto eliminado exitosamente" });
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.Problem(detail: ex.Message);
        }
    }
}
