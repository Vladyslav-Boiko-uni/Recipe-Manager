using Microsoft.AspNetCore.Mvc;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Interfaces;
using RecipeManager.Enums;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/recipes")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;

    public RecipesController(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecipes(
        [FromQuery] RecipeQueryDto filter)
    {
        if (filter.CategoryId.HasValue &&
            filter.CategoryId.Value <= 0)
        {
            return BadRequest("ID kategorie musi byt vacsie ako 0.");
        }

        if (filter.MaxTime.HasValue &&
            filter.MaxTime.Value <= 0)
        {
            return BadRequest("Maximalny cas pripravy musi byt vacsi ako 0.");
        }

        if (filter.MinServings.HasValue &&
            filter.MinServings.Value <= 0)
        {
            return BadRequest("Minimalny pocet porcii musi byt vacsi ako 0.");
        }

        var sortBy = filter.SortBy?.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(sortBy) &&
            sortBy != "name" &&
            sortBy != "time" &&
            sortBy != "servings" &&
            sortBy != "created")
        {
            return BadRequest("Neplatny sposob zoradovania.");
        }

        if (filter.Page <= 0)
        {
            return BadRequest("Cislo stranky musi byt vacsie ako 0.");
        }

        if (filter.PageSize < 1 || filter.PageSize > 100)
        {
            return BadRequest("Velkost stranky musi byt od 1 do 100.");
        }

        var recipes = await _recipeService.GetRecipesAsync(filter);

        return Ok(recipes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRecipeById(int id)
    {
        var recipe = await _recipeService.GetRecipeByIdAsync(id);

        if (recipe == null)
        {
            return NotFound("Recept neexistuje.");
        }

        return Ok(recipe);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRecipe(
        CreateRecipeDto dto)
    {
        var result = await _recipeService.CreateRecipeAsync(dto);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Recipe != null =>
                CreatedAtAction(
                    nameof(GetRecipeById),
                    new { id = result.Recipe.Id },
                    result.Recipe),

            RecipeWriteStatus.NotFound =>
                NotFound(result.Message),

            RecipeWriteStatus.CategoryNotFound or
            RecipeWriteStatus.IngredientNotFound or
            RecipeWriteStatus.InvalidQuantity or
            RecipeWriteStatus.DuplicateIngredient or
            RecipeWriteStatus.InvalidData =>
                BadRequest(result.Message),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRecipe(
        int id, UpdateRecipeDto dto)
    {
        var result = await _recipeService.UpdateRecipeAsync(id, dto);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Recipe != null =>
                Ok(result.Recipe),

            RecipeWriteStatus.NotFound =>
                NotFound(result.Message),

            RecipeWriteStatus.CategoryNotFound or
            RecipeWriteStatus.IngredientNotFound or
            RecipeWriteStatus.InvalidQuantity or
            RecipeWriteStatus.DuplicateIngredient or
            RecipeWriteStatus.InvalidData =>
                BadRequest(result.Message),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRecipe(int id)
    {
        var deleted = await _recipeService.DeleteRecipeAsync(id);

        if (!deleted)
        {
            return NotFound("Recept neexistuje.");
        }

        return NoContent();
    }
}