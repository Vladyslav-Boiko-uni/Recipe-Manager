using RecipeManager.DTOs.Ingredients;
using RecipeManager.Enums;
using RecipeManager.Results;

namespace RecipeManager.Interfaces;

public interface IIngredientService
{
    Task<PagedResult<IngredientDto>> GetIngredientsAsync(
        IngredientQueryDto filter,
        CancellationToken cancellationToken);

    Task<IngredientDto?> GetIngredientByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IngredientDto> CreateIngredientAsync(
        CreateIngredientDto dto,
        CancellationToken cancellationToken);

    Task<IngredientDto?> UpdateIngredientAsync(
        int id,
        UpdateIngredientDto dto,
        CancellationToken cancellationToken);

    Task<DeleteIngredientResult> DeleteIngredientAsync(
        int id,
        CancellationToken cancellationToken);
}