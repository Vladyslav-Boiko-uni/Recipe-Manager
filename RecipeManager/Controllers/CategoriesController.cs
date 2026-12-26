using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Models;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly RecipeDbContext _dbContext;

    public CategoriesController(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _dbContext.Categories.ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _dbContext.Categories.FindAsync(id);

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

        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync();

        return Created($"/api/categories/{category.Id}", category);
    }
}