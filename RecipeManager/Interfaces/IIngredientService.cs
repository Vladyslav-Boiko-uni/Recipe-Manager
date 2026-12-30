using RecipeManager.DTOs.Ingredients;
using RecipeManager.Enums;
using RecipeManager.Results;

namespace RecipeManager.Interfaces;

public interface IIngredientService
{
    Task<PagedResult<IngredientDto>> GetIngredientsAsync(
        IngredientQueryDto filter);

    Task<IngredientDto?> GetIngredientByIdAsync(int id);

    Task<IngredientDto> CreateIngredientAsync(
        CreateIngredientDto dto);

    Task<IngredientDto?> UpdateIngredientAsync(
        int id, UpdateIngredientDto dto);

    Task<DeleteIngredientResult> DeleteIngredientAsync(int id);
}