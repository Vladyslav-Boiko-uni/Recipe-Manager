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
    private readonly IRecipeExportService _recipeExportService;

    public RecipesController(
        IRecipeService recipeService,
        IRecipeExportService recipeExportService)
    {
        _recipeService = recipeService;
        _recipeExportService = recipeExportService;
    }

    [HttpGet]
    public async Task<IActionResult> GetRecipes(
        [FromQuery] RecipeQueryDto filter,
        CancellationToken cancellationToken)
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

        var recipes = await _recipeService
            .GetRecipesAsync(filter, cancellationToken);

        return Ok(recipes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetRecipeById(
        int id,
        CancellationToken cancellationToken)
    {
        var recipe = await _recipeService
            .GetRecipeByIdAsync(id, cancellationToken);

        if (recipe == null)
        {
            return NotFound("Recept neexistuje.");
        }

        return Ok(recipe);
    }
    
    [HttpGet("{id:int}/scaled")]
    public async Task<IActionResult> GetScaledRecipe(
        int id,
        [FromQuery] int servings,
        CancellationToken cancellationToken)
    {
        var result = await _recipeService.GetScaledRecipeAsync(
            id, servings, cancellationToken);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Data != null
                => Ok(result.Data),

            RecipeWriteStatus.NotFound
                => NotFound(result.Message),

            RecipeWriteStatus.InvalidData
                => BadRequest(result.Message),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }
    
    [HttpPatch("{id:int}/servings")]
    public async Task<IActionResult> UpdateRecipeServings(
        int id,
        [FromBody] UpdateRecipeServingsDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _recipeService.UpdateRecipeServingsAsync(
            id, dto, cancellationToken);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Data != null
                => Ok(result.Data),

            RecipeWriteStatus.NotFound
                => NotFound(result.Message),

            RecipeWriteStatus.InvalidData
                => BadRequest(result.Message),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }

    [HttpPost]
    public async Task<IActionResult> CreateRecipe(
        CreateRecipeDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _recipeService
            .CreateRecipeAsync(dto, cancellationToken);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Data != null =>
                CreatedAtAction(
                    nameof(GetRecipeById),
                    new { id = result.Data.Id },
                    result.Data),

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
        int id,
        UpdateRecipeDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _recipeService
            .UpdateRecipeAsync(id, dto, cancellationToken);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Data != null =>
                Ok(result.Data),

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
    
    [HttpPost("{id:int}/ingredients")]
    public async Task<IActionResult> AddIngredient(
        int id,
        RecipeIngredientInputDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _recipeService.AddIngredientAsync(
            id, dto, cancellationToken);

        return result.Status switch
        {
            RecipeWriteStatus.Success when result.Data != null
                => Ok(result.Data),

            RecipeWriteStatus.NotFound or
                RecipeWriteStatus.IngredientNotFound
                => NotFound(result.Message),

            RecipeWriteStatus.InvalidQuantity
                => BadRequest(result.Message),

            RecipeWriteStatus.DuplicateIngredient
                => Conflict(result.Message),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRecipe(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await _recipeService.DeleteRecipeAsync(
            id, cancellationToken);

        if (!deleted)
        {
            return NotFound("Recept neexistuje.");
        }

        return NoContent();
    }
    
    [HttpGet("export")]
    public async Task<IActionResult> ExportRecipes(
        [FromQuery] string? format,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return BadRequest(
                "Format exportu je povinny.");
        }

        var exporter = _recipeExportService.GetExporter(format);

        if (exporter == null)
        {
            return BadRequest(
                "Nepodporovany format exportu.");
        }

        var recipes = await _recipeService.GetAllRecipesAsync(
            cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        var fileName = $"recipes.{exporter.Format}";

        Response.ContentType = exporter.ContentType;

        Response.Headers["Content-Disposition"] =
            $"attachment; filename=\"{fileName}\"";

        await exporter.ExportAsync(
            recipes,
            Response.Body,
            cancellationToken);

        return new EmptyResult();
    }
}