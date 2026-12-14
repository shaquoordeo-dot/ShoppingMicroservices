using Microsoft.AspNetCore.Mvc;
using CategoryService.DTOs;
using CategoryService.Services;

namespace CategoryService.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories =
                await _categoryService.GetAllCategoriesAsync();

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category =
                await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            CategoryRequestDto category)
        {
            var createdCategory =
                await _categoryService.CreateCategoryAsync(category);

            return CreatedAtAction(
                nameof(GetCategory),
                new { id = createdCategory.Id },
                createdCategory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id, CategoryRequestDto category)
        {
            var updated =
                await _categoryService.UpdateCategoryAsync(id, category);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var deleted =
                await _categoryService.DeleteCategoryAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}