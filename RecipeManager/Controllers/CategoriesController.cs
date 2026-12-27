using Microsoft.AspNetCore.Mvc;
using RecipeManager.Models;
using RecipeManager.Interfaces;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _categoryService.GetCategoriesAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
        {
            return NotFound("Kategoria neexistuje.");
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return BadRequest("Nazov kategorie je povinny.");
        }

        var createdCategory = await _categoryService.CreateCategoryAsync(category);

        return Created(
            $"/api/categories/{createdCategory.Id}",
            createdCategory);
    }
}