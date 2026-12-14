using CategoryService.DTOs;
using CategoryService.Models;

namespace CategoryService.Mappings
{
    public static class CategoryMapper
    {
        public static Category ToEntity(CategoryRequestDto dto)
        {
            return new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive
            };
        }

        public static CategoryResponseDto ToResponseDto(Category category)
        {
            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedDate = category.CreatedDate
            };
        }
    }
}