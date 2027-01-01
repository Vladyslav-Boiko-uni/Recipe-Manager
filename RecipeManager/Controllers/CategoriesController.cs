using Microsoft.AspNetCore.Mvc;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Categories;
using RecipeManager.Enums;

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
    public async Task<IActionResult> GetCategories(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService
            .GetCategoriesAsync(cancellationToken);

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategoryById(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService
            .GetCategoryByIdAsync(id, cancellationToken);

        if (category == null)
        {
            return NotFound("Kategoria neexistuje.");
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(
        CreateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazov kategorie je povinny.");
        }

        var createdCategory = await _categoryService
            .CreateCategoryAsync(dto, cancellationToken);

        return Created(
            $"/api/categories/{createdCategory.Id}",
            createdCategory);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(
        int id,
        UpdateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazov kategorie je povinny.");
        }

        var category = await _categoryService
            .UpdateCategoryAsync(id, dto, cancellationToken);

        if (category == null)
        {
            return NotFound("Kategoria neexistuje.");
        }

        return Ok(category);
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _categoryService
            .DeleteCategoryAsync(id, cancellationToken);

        return result switch
        {
            DeleteCategoryResult.Deleted => NoContent(),

            DeleteCategoryResult.NotFound =>
                NotFound("Kategoria neexistuje."),

            DeleteCategoryResult.HasRecipes =>
                Conflict("Kategoria obsahuje recepty."),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }
}