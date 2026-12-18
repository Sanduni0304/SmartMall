using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.DTOs;
using SmartMall.API.Services;
using Npgsql;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoryService;

        public CategoriesController(
            CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Categories
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<CategoryDTO>>>
            GetCategories()
        {
            var categories =
                await _categoryService.GetAllAsync();

            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategoryDTO>>
            GetCategory(int id)
        {
            var category =
                await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            return Ok(category);
        }

        // POST: api/Categories
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<CategoryDTO>>
            CreateCategory(CreateCategoryDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.CategoryType))
            {
                return BadRequest(new
                {
                    message = "Name and category type are required."
                });
            }

            var exists = await _categoryService.ExistsAsync(
                dto.Name,
                dto.CategoryType
            );

            if (exists)
            {
                return Conflict(new
                {
                    message = "This category already exists."
                });
            }

            var category =
                await _categoryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetCategory),
                new { id = category.Id },
                category
            );
        }

        // PUT: api/Categories/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<CategoryDTO>>
            UpdateCategory(int id, UpdateCategoryDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.CategoryType))
            {
                return BadRequest(new
                {
                    message = "Name and category type are required."
                });
            }

            var existingCategory =
                await _categoryService.GetByIdAsync(id);

            if (existingCategory == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            var exists = await _categoryService.ExistsAsync(
                dto.Name,
                dto.CategoryType,
                id
            );

            if (exists)
            {
                return Conflict(new
                {
                    message = "This category already exists."
                });
            }

            // Prevent changing the type of a category in use
            if (!string.Equals(
                    existingCategory.CategoryType,
                    dto.CategoryType.Trim(),
                    StringComparison.Ordinal) &&
                await _categoryService.IsInUseAsync(id))
            {
                return Conflict(new
                {
                    message =
                        "Cannot change the type of a category that is in use."
                });
            }

            var category =
                await _categoryService.UpdateAsync(id, dto);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            return Ok(category);
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            DeleteCategory(int id)
        {
            var category =
                await _categoryService.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Category not found."
                });
            }

            var isInUse =
                await _categoryService.IsInUseAsync(id);

            if (isInUse)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this category because it is currently in use."
                });
            }

            try
            {
                var deleted =
                    await _categoryService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Category not found."
                    });
                }

                return NoContent();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg &&
                      pg.SqlState ==
                      PostgresErrorCodes.ForeignKeyViolation)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this category because other records reference it."
                });
            }
        }
    }
}