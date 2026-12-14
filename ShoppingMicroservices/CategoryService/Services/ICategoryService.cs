using CategoryService.DTOs;

namespace CategoryService.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync();

        Task<CategoryResponseDto?> GetCategoryByIdAsync(int id);

        Task<CategoryResponseDto> CreateCategoryAsync(
            CategoryRequestDto category);

        Task<bool> UpdateCategoryAsync(
            int id, CategoryRequestDto category);

        Task<bool> DeleteCategoryAsync(int id);
    }
}