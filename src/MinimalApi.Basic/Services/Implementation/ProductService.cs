using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MinimalApi.Basic.Data;
using MinimalApi.Basic.Domain.Dtos;
using MinimalApi.Basic.Services.Interfaces;

namespace MinimalApi.Basic.Services.Implementation;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProducts()
    {
        var products = new List<ProductDto>();

        using var connection = (SqlConnection)_context.CreateConnection;
        await connection.OpenAsync();

        using var command = new SqlCommand("USP_Product_GetAll", connection);
        command.CommandType = CommandType.StoredProcedure;

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(
                new ProductDto(
                    reader["Name"].ToString()!,
                    reader["Description"]?.ToString() ?? string.Empty,
                    reader["Sku"].ToString()!,
                    Convert.ToDecimal(reader["Price"]),
                    Convert.ToDateTime(reader["StartDate"]),
                    Convert.ToDateTime(reader["EndDate"])
                )
            );
        }
        return products;
    }

    public async Task CreateProduct(ProductDto product)
    {
        using var connection = (SqlConnection)_context.CreateConnection;
        await connection.OpenAsync();

        using var command = new SqlCommand("USP_Product_Register", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = product.Name;
        command.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = string.IsNullOrEmpty(
            product.Description
        )
            ? DBNull.Value
            : product.Description;
        command.Parameters.Add("@Sku", SqlDbType.VarChar, 250).Value = product.SKU;
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
        command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = product.StartDate;
        command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = product.EndDate;

        try
        {
            await command.ExecuteNonQueryAsync();
        }
        catch (SqlException sqlError)
        {
            if (sqlError.Number == 2627 || sqlError.Number == 2601)
            {
                throw new InvalidOperationException(
                    $"El producto con SKU '{product.SKU}' ya existe.",
                    sqlError
                );
            }
            throw new InvalidOperationException(
                $"Error de base de datos: {sqlError.Message}",
                sqlError
            );
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al crear el product {ex.Message}");
        }
    }

    public async Task<ProductDto?> GetProductById(int id)
    {
        using var connection = (SqlConnection)_context.CreateConnection;
        await connection.OpenAsync();

        using var command = new SqlCommand("USP_Product_GetById", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new ProductDto(
                reader["Name"].ToString()!,
                reader["Description"]?.ToString() ?? string.Empty,
                reader["Sku"].ToString()!,
                Convert.ToDecimal(reader["Price"]),
                Convert.ToDateTime(reader["StartDate"]),
                Convert.ToDateTime(reader["EndDate"])
            );
        }

        return null;
    }

    public async Task UpdateProduct(int id, ProductDto product)
    {
        using var connection = (SqlConnection)_context.CreateConnection;
        await connection.OpenAsync();

        using var command = new SqlCommand("USP_Product_Update", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = product.Name;
        command.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = string.IsNullOrEmpty(
            product.Description
        )
            ? DBNull.Value
            : product.Description;
        command.Parameters.Add("@Sku", SqlDbType.VarChar, 250).Value = product.SKU;
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
        command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = product.StartDate;
        command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = product.EndDate;

        try
        {
            var rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0)
            {
                throw new InvalidOperationException($"No se encontró el producto con ID {id}");
            }
        }
        catch (SqlException sqlError)
        {
            if (sqlError.Number == 2627 || sqlError.Number == 2601)
            {
                throw new InvalidOperationException(
                    $"El producto con SKU '{product.SKU}' ya existe.",
                    sqlError
                );
            }
            throw new InvalidOperationException(
                $"Error de base de datos: {sqlError.Message}",
                sqlError
            );
        }
    }

    public async Task DeleteProduct(int id)
    {
        using var connection = (SqlConnection)_context.CreateConnection;
        await connection.OpenAsync();

        using var command = new SqlCommand("USP_Product_Delete", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        var rowsAffected = await command.ExecuteNonQueryAsync();
        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"No se encontró el producto con ID {id}");
        }
    }
}
