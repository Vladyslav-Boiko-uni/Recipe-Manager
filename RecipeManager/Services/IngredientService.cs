using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Ingredients;
using RecipeManager.Mappers;
using RecipeManager.Enums;
using RecipeManager.Results;
using RecipeManager.Models;

namespace RecipeManager.Services;

public class IngredientService : IIngredientService
{
    private readonly RecipeDbContext _dbContext;

    public IngredientService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<IngredientDto>> GetIngredientsAsync(
        IngredientQueryDto filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Ingredients
            .AsNoTracking()
            .AsQueryable();

        var totalCount = await query.CountAsync(cancellationToken);

        var orderedQuery = query.OrderBy(i => i.Id);

        var skip = (long)(filter.Page - 1) * filter.PageSize;

        var ingredients = skip >= totalCount
            ? new List<Ingredient>()
            : await orderedQuery
                .Skip((int)skip)
                .Take(filter.PageSize)
                .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            (double)totalCount / filter.PageSize);

        return new PagedResult<IngredientDto>
        {
            Items = ingredients
                .Select(IngredientMapper.ToDto)
                .ToList(),

            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<IngredientDto?> GetIngredientByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var ingredient = await _dbContext.Ingredients
            .FindAsync(new object[] { id }, cancellationToken);

        if (ingredient == null)
        {
            return null;
        }

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<IngredientDto> CreateIngredientAsync(
        CreateIngredientDto dto,
        CancellationToken cancellationToken)
    {
        var ingredient = IngredientMapper.ToModel(dto);

        _dbContext.Ingredients.Add(ingredient);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<IngredientDto?> UpdateIngredientAsync(
        int id,
        UpdateIngredientDto dto,
        CancellationToken cancellationToken)
    {
        var ingredient = await _dbContext.Ingredients
            .FindAsync(new object[] { id }, cancellationToken);

        if (ingredient == null)
        {
            return null;
        }

        IngredientMapper.UpdateModel(ingredient, dto);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return IngredientMapper.ToDto(ingredient);
    }

    public async Task<DeleteIngredientResult> DeleteIngredientAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var ingredient = await _dbContext.Ingredients
            .FindAsync(new object[] { id }, cancellationToken);

        if (ingredient == null)
        {
            return DeleteIngredientResult.NotFound;
        }

        var isUsed = await _dbContext.RecipeIngredients
            .AnyAsync(ri => ri.IngredientId == id, cancellationToken);

        if (isUsed)
        {
            return DeleteIngredientResult.UsedInRecipes;
        }

        _dbContext.Ingredients.Remove(ingredient);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return DeleteIngredientResult.Deleted;
    }
}