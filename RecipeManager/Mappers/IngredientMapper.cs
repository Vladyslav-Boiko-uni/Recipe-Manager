using RecipeManager.Models;
using RecipeManager.DTOs.Ingredients;

namespace RecipeManager.Mappers;

public static class IngredientMapper
{
    public static IngredientDto ToDto(Ingredient ingredient)
    {
        return new IngredientDto
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
            Unit = ingredient.Unit
        };
    }

    public static Ingredient ToModel(CreateIngredientDto dto)
    {
        return new Ingredient
        {
            Name = dto.Name,
            Unit = dto.Unit
        };
    }

    public static void UpdateModel(
        Ingredient ingredient, UpdateIngredientDto dto)
    {
        ingredient.Name = dto.Name;
        ingredient.Unit = dto.Unit;
    }
}