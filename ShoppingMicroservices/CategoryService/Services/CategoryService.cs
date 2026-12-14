using CategoryService.DTOs;
using CategoryService.Mappings;
using CategoryService.Repositories;

namespace CategoryService.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(
            ICategoryRepository categoryRepository,
            ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CategoryResponseDto>>
            GetAllCategoriesAsync()
        {
            _logger.LogInformation("Fetching all categories");

            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(CategoryMapper.ToResponseDto);
        }

        public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
                return null;

            return CategoryMapper.ToResponseDto(category);
        }

        public async Task<CategoryResponseDto> CreateCategoryAsync(
            CategoryRequestDto category)
        {
            _logger.LogInformation(
                "Creating category: {CategoryName}", category.Name);

            var newCategory = CategoryMapper.ToEntity(category);

            await _categoryRepository.AddAsync(newCategory);

            _logger.LogInformation(
                "Category created: {CategoryId}", newCategory.Id);

            return CategoryMapper.ToResponseDto(newCategory);
        }

        public async Task<bool> UpdateCategoryAsync(
            int id, CategoryRequestDto category)
        {
            _logger.LogInformation("Updating category ID: {CategoryId}", id);

            var existingCategory =
                await _categoryRepository.GetByIdAsync(id);

            if (existingCategory == null)
            {
                _logger.LogWarning("Category not found: {CategoryId}", id);
                return false;
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.IsActive = category.IsActive;

            await _categoryRepository.UpdateAsync(existingCategory);

            _logger.LogInformation("Category updated: {CategoryId}", id);

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            _logger.LogInformation("Deleting category ID: {CategoryId}", id);

            var deleted = await _categoryRepository.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Category not found: {CategoryId}", id);
                return false;
            }

            _logger.LogInformation("Category deleted: {CategoryId}", id);

            return true;
        }
    }
}