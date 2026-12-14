using ProductService.DTOs;

namespace ProductService.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

        Task<ProductResponseDto?> GetProductByIdAsync(int id);

        Task<ProductResponseDto> CreateProductAsync(ProductRequestDto product);

        Task<bool> UpdateProductAsync(int id, ProductRequestDto product);

        Task<bool> DeleteProductAsync(int id);
    }
}
