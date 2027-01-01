using RecipeManager.Models;
using RecipeManager.DTOs.Recipes;

namespace RecipeManager.Mappers;

public static class RecipeMapper
{
    public static RecipeIngredientDto ToIngredientDto(
        RecipeIngredient recipeIngredient)
    {
        return new RecipeIngredientDto
        {
            IngredientId = recipeIngredient.IngredientId,
            Name = recipeIngredient.Ingredient?.Name ?? string.Empty,
            Quantity = recipeIngredient.Quantity,
            Unit = recipeIngredient.Ingredient?.Unit ?? string.Empty
        };
    }

    public static RecipeDto ToDto(Recipe recipe)
    {
        return new RecipeDto
        {
            Id = recipe.Id,
            Name = recipe.Name,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            PreparationTime = recipe.PreparationTime,
            Servings = recipe.Servings,
            CreatedAt = recipe.CreatedAt,
            CategoryId = recipe.CategoryId,
            CategoryName = recipe.Category?.Name ?? string.Empty,

            Ingredients = recipe.RecipeIngredients
                .Select(ToIngredientDto)
                .ToList()
        };
    }

    public static Recipe ToModel(CreateRecipeDto dto)
    {
        return new Recipe
        {
            Name = dto.Name,
            Description = dto.Description,
            Instructions = dto.Instructions,
            PreparationTime = dto.PreparationTime,
            Servings = dto.Servings,
            CategoryId = dto.CategoryId
        };
    }

    public static void UpdateModel(
        Recipe recipe,
        UpdateRecipeDto dto)
    {
        recipe.Name = dto.Name;
        recipe.Description = dto.Description;
        recipe.Instructions = dto.Instructions;
        recipe.PreparationTime = dto.PreparationTime;
        recipe.Servings = dto.Servings;
        recipe.CategoryId = dto.CategoryId;
    }
}