using Microsoft.AspNetCore.Mvc;
using RecipeManager.DTOs.Ingredients;
using RecipeManager.Interfaces;
using RecipeManager.Enums;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/ingredients")]
public class IngredientsController : ControllerBase
{
    private readonly IIngredientService _ingredientService;

    public IngredientsController(IIngredientService ingredientService)
    {
        _ingredientService = ingredientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetIngredients(
        [FromQuery] IngredientQueryDto filter,
        CancellationToken cancellationToken)
    {
        if (filter.Page <= 0)
        {
            return BadRequest(
                "Cislo stranky musi byt vacsie ako 0.");
        }

        if (filter.PageSize < 1 || filter.PageSize > 100)
        {
            return BadRequest(
                "Velkost stranky musi byt od 1 do 100.");
        }

        var ingredients = await _ingredientService
            .GetIngredientsAsync(filter, cancellationToken);

        return Ok(ingredients);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetIngredientById(
        int id,
        CancellationToken cancellationToken)
    {
        var ingredient = await _ingredientService
            .GetIngredientByIdAsync(id, cancellationToken);

        if (ingredient == null)
        {
            return NotFound("Ingrediencia neexistuje.");
        }

        return Ok(ingredient);
    }

    [HttpPost]
    public async Task<IActionResult> CreateIngredient(
        CreateIngredientDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazov ingrediencie je povinny.");
        }

        if (string.IsNullOrWhiteSpace(dto.Unit))
        {
            return BadRequest("Jednotka ingrediencie je povinna.");
        }

        var createdIngredient = await _ingredientService
            .CreateIngredientAsync(dto, cancellationToken);

        return Created(
            $"/api/ingredients/{createdIngredient.Id}",
            createdIngredient);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateIngredient(
        int id,
        UpdateIngredientDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazov ingrediencie je povinny.");
        }

        if (string.IsNullOrWhiteSpace(dto.Unit))
        {
            return BadRequest("Jednotka ingrediencie je povinna.");
        }

        var updatedIngredient = await _ingredientService
            .UpdateIngredientAsync(id, dto, cancellationToken);

        if (updatedIngredient == null)
        {
            return NotFound("Ingrediencia neexistuje.");
        }

        return Ok(updatedIngredient);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteIngredient(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _ingredientService
            .DeleteIngredientAsync(id, cancellationToken);

        return result switch
        {
            DeleteIngredientResult.Deleted =>
                NoContent(),

            DeleteIngredientResult.NotFound =>
                NotFound("Ingrediencia neexistuje."),

            DeleteIngredientResult.UsedInRecipes =>
                Conflict("Ingrediencia sa pouziva v receptoch."),

            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }
}