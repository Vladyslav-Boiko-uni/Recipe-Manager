using RecipeManager.DTOs.Recipes;
using RecipeManager.Results;

namespace RecipeManager.Interfaces;

public interface IRecipeService
{
    Task<List<RecipeDto>> GetRecipesAsync(string? search = null);

    Task<RecipeDto?> GetRecipeByIdAsync(int id);

    Task<RecipeWriteResult> CreateRecipeAsync(CreateRecipeDto dto);

    Task<RecipeWriteResult> UpdateRecipeAsync(int id, UpdateRecipeDto dto);

    Task<bool> DeleteRecipeAsync(int id);
}