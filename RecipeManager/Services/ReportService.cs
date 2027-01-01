using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.DTOs.Reports;
using RecipeManager.Interfaces;

namespace RecipeManager.Services;

public class ReportService : IReportService
{
    private readonly RecipeDbContext _dbContext;

    public ReportService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RecipeReportDto> GetReportAsync(
        CancellationToken cancellationToken)
    {
        var summary = await GetSummaryAsync(cancellationToken);

        var categoryStatistics =
            await GetCategoryStatisticsAsync(cancellationToken);

        var ingredientUsage =
            await GetIngredientUsageAsync(cancellationToken);

        return new RecipeReportDto
        {
            Summary = summary,
            CategoryStatistics = categoryStatistics,
            IngredientUsage = ingredientUsage
        };
    }

    private async Task<RecipeSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken)
    {
        int totalRecipes = await _dbContext.Recipes
            .CountAsync(cancellationToken);

        int totalCategories = await _dbContext.Categories
            .CountAsync(cancellationToken);

        int totalIngredients = await _dbContext.Ingredients
            .CountAsync(cancellationToken);

        double? average = await _dbContext.Recipes
            .AverageAsync(
                r => (double?)r.PreparationTime,
                cancellationToken);

        return new RecipeSummaryDto
        {
            TotalRecipes = totalRecipes,
            TotalCategories = totalCategories,
            TotalIngredients = totalIngredients,
            AveragePreparationTime = Math.Round(average ?? 0, 2)
        };
    }

    private async Task<List<CategoryStatisticsDto>>
        GetCategoryStatisticsAsync(
            CancellationToken cancellationToken)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .Select(c => new CategoryStatisticsDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                RecipeCount = c.Recipes.Count()
            })
            .OrderByDescending(x => x.RecipeCount)
            .ThenBy(x => x.CategoryName)
            .ThenBy(x => x.CategoryId)
            .ToListAsync(cancellationToken);
    }

    private async Task<List<IngredientUsageDto>>
        GetIngredientUsageAsync(
            CancellationToken cancellationToken)
    {
        var usageCounts = await _dbContext.RecipeIngredients
            .GroupBy(ri => ri.IngredientId)
            .Select(g => new
            {
                IngredientId = g.Key,
                RecipeCount = g.Count()
            })
            .ToDictionaryAsync(
                x => x.IngredientId,
                x => x.RecipeCount,
                cancellationToken);

        var ingredients = await _dbContext.Ingredients
            .AsNoTracking()
            .Select(i => new
            {
                i.Id,
                i.Name
            })
            .ToListAsync(cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        return ingredients
            .Select(i => new IngredientUsageDto
            {
                IngredientId = i.Id,
                IngredientName = i.Name,
                RecipeCount = usageCounts.GetValueOrDefault(i.Id, 0)
            })
            .OrderByDescending(x => x.RecipeCount)
            .ThenBy(x => x.IngredientName)
            .ThenBy(x => x.IngredientId)
            .ToList();
    }
}