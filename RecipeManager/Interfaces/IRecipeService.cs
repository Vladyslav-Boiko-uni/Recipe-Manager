using RecipeManager.DTOs.Recipes;
using RecipeManager.Results;
using RecipeManager.Enums;

namespace RecipeManager.Interfaces;

public interface IRecipeService
{
    Task<PagedResult<RecipeDto>> GetRecipesAsync(RecipeQueryDto filter);

    Task<RecipeDto?> GetRecipeByIdAsync(int id);

    Task<OperationResult<RecipeWriteStatus, RecipeDto>> CreateRecipeAsync(
        CreateRecipeDto dto);

    Task<OperationResult<RecipeWriteStatus, RecipeDto>> UpdateRecipeAsync(
        int id, UpdateRecipeDto dto);

    Task<bool> DeleteRecipeAsync(int id);
    
    Task<List<RecipeDto>> GetAllRecipesAsync();
}