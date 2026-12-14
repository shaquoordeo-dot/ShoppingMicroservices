using ProductService.Repositories;
using ProductService.DTOs;
using ProductService.Models;
using ProductService.Mappings;

namespace ProductService.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IProductRepository productRepository,
            ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            _logger.LogInformation("Fetching all products");

            var products = await _productRepository.GetAllAsync();

            return products.Select(ProductMapper.ToResponseDto);
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                return null;

            return ProductMapper.ToResponseDto(product);
        }

        public async Task<ProductResponseDto> CreateProductAsync(ProductRequestDto product)
        {
            _logger.LogInformation("Creating product: {ProductName}", product.Name);

            var newProduct = ProductMapper.ToEntity(product);

            await _productRepository.AddAsync(newProduct);

            _logger.LogInformation("Product created: {ProductId}", newProduct.Id);

            return ProductMapper.ToResponseDto(newProduct);
        }

        public async Task<bool> UpdateProductAsync(int id, ProductRequestDto product)
        {
            _logger.LogInformation("Updating product ID: {ProductId}", id);

            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                _logger.LogWarning("Product not found: {ProductId}", id);
                return false;
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.Category = product.Category;
            existingProduct.IsActive = product.IsActive;

            await _productRepository.UpdateAsync(existingProduct);

            _logger.LogInformation("Product updated: {ProductId}", id);

            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            _logger.LogInformation("Deleting product ID: {ProductId}", id);

            var deleted = await _productRepository.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Product not found: {ProductId}", id);
                return false;
            }

            _logger.LogInformation("Product deleted: {ProductId}", id);

            return true;
        }
    }
}