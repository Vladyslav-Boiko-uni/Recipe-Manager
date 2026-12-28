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
    public async Task<IActionResult> GetIngredients()
    {
        var ingredients = await _ingredientService.GetIngredientsAsync();

        return Ok(ingredients);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetIngredientById(int id)
    {
        var ingredient = await _ingredientService.GetIngredientByIdAsync(id);

        if (ingredient == null)
        {
            return NotFound("Ingrediencia neexistuje.");
        }

        return Ok(ingredient);
    }

    [HttpPost]
    public async Task<IActionResult> CreateIngredient(
        CreateIngredientDto dto)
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
            .CreateIngredientAsync(dto);

        return Created(
            $"/api/ingredients/{createdIngredient.Id}",
            createdIngredient);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateIngredient(
        int id, UpdateIngredientDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazov ingrediencie je povinny.");
        }

        if (string.IsNullOrWhiteSpace(dto.Unit))
        {
            return BadRequest("Jednotka ingrediencie je povinna.");
        }

        var ingredient = await _ingredientService
            .UpdateIngredientAsync(id, dto);

        if (ingredient == null)
        {
            return NotFound("Ingrediencia neexistuje.");
        }

        return Ok(ingredient);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteIngredient(int id)
    {
        var result = await _ingredientService.DeleteIngredientAsync(id);

        return result switch
        {
            DeleteIngredientResult.Deleted => NoContent(),
            DeleteIngredientResult.NotFound =>
                NotFound("Ingrediencia neexistuje."),
            DeleteIngredientResult.UsedInRecipes =>
                Conflict("Ingrediencia sa pouziva v receptoch."),
            _ => StatusCode(500, "Nastala neocekavana chyba.")
        };
    }
}