using RecipeManager.DTOs.Ingredients;
using RecipeManager.Enums;

namespace RecipeManager.Interfaces;

public interface IIngredientService
{
    Task<List<IngredientDto>> GetIngredientsAsync();

    Task<IngredientDto?> GetIngredientByIdAsync(int id);

    Task<IngredientDto> CreateIngredientAsync(
        CreateIngredientDto dto);

    Task<IngredientDto?> UpdateIngredientAsync(
        int id, UpdateIngredientDto dto);

    Task<DeleteIngredientResult> DeleteIngredientAsync(int id);
}