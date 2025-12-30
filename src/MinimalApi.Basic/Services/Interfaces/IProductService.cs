using MinimalApi.Basic.Domain.Dtos;

namespace MinimalApi.Basic.Services.Interfaces
{
    public interface IProductService
    {
        Task CreateProduct(ProductDto product);
        Task<IEnumerable<ProductDto>> GetAllProducts();
        Task<ProductDto?> GetProductById(int id);
        Task UpdateProduct(int id, ProductDto product);
        Task DeleteProduct(int id);
    }
}
