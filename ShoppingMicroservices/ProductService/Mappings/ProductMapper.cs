using ProductService.DTOs;
using ProductService.Models;

namespace ProductService.Mappings
{
    public static class ProductMapper
    {
        // Request DTO to Entity
        public static Product ToEntity(ProductRequestDto dto)
        {
            return new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                Category = dto.Category,
                IsActive = dto.IsActive
            };
        }

        // Entity to Response DTO
        public static ProductResponseDto ToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                Category = product.Category,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate
            };
        }
    }
}