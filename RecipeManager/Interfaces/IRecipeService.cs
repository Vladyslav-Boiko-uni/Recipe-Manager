using RecipeManager.DTOs.Recipes;
using RecipeManager.Enums;
using RecipeManager.Results;

namespace RecipeManager.Interfaces;

public interface IRecipeService
{
    Task<PagedResult<RecipeDto>> GetRecipesAsync(
        RecipeQueryDto filter,
        CancellationToken cancellationToken);

    Task<RecipeDto?> GetRecipeByIdAsync(
        int id,
        CancellationToken cancellationToken);
    
    Task<OperationResult<RecipeWriteStatus, RecipeDto>> GetScaledRecipeAsync(
        int id,
        int servings,
        CancellationToken cancellationToken);
    
    Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        UpdateRecipeServingsAsync(
            int id,
            UpdateRecipeServingsDto dto,
            CancellationToken cancellationToken);

    Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        CreateRecipeAsync(
            CreateRecipeDto dto,
            CancellationToken cancellationToken);

    Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        UpdateRecipeAsync(
            int id,
            UpdateRecipeDto dto,
            CancellationToken cancellationToken);
    
    Task<OperationResult<RecipeWriteStatus, RecipeDto>> AddIngredientAsync(
        int id,
        RecipeIngredientInputDto dto,
        CancellationToken cancellationToken);
    
    Task<bool> DeleteRecipeAsync(
        int id,
        CancellationToken cancellationToken);

    Task<List<RecipeDto>> GetAllRecipesAsync(
        CancellationToken cancellationToken);
}