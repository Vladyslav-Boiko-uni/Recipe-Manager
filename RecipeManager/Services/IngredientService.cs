using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Ingredients;
using RecipeManager.Mappers;
using RecipeManager.Enums;

namespace RecipeManager.Services;

public class IngredientService : IIngredientService
{
    private readonly RecipeDbContext _dbContext;

    public IngredientService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<IngredientDto>> GetIngredientsAsync()
    {
        var ingredients = await _dbContext.Ingredients.ToListAsync();

        var ingredientDtos = ingredients
            .Select(IngredientMapper.ToDto)
            .ToList();

        return ingredientDtos;
    }

    public async Task<IngredientDto?> GetIngredientByIdAsync(int id)
    {
        var ingredient = await _dbContext.Ingredients.FindAsync(id);

        if (ingredient == null)
        {
            return null;
        }

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<IngredientDto> CreateIngredientAsync(
        CreateIngredientDto dto)
    {
        var ingredient = IngredientMapper.ToModel(dto);

        _dbContext.Ingredients.Add(ingredient);

        await _dbContext.SaveChangesAsync();

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<IngredientDto?> UpdateIngredientAsync(
        int id, UpdateIngredientDto dto)
    {
        var ingredient = await _dbContext.Ingredients.FindAsync(id);

        if (ingredient == null)
        {
            return null;
        }

        IngredientMapper.UpdateModel(ingredient, dto);

        await _dbContext.SaveChangesAsync();

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<DeleteIngredientResult> DeleteIngredientAsync(int id)
    {
        var ingredient = await _dbContext.Ingredients.FindAsync(id);

        if (ingredient == null)
        {
            return DeleteIngredientResult.NotFound;
        }

        var usedInRecipes = await _dbContext.RecipeIngredients
            .AnyAsync(ri => ri.IngredientId == id);

        if (usedInRecipes)
        {
            return DeleteIngredientResult.UsedInRecipes;
        }

        _dbContext.Ingredients.Remove(ingredient);

        await _dbContext.SaveChangesAsync();

        return DeleteIngredientResult.Deleted;
    }
}