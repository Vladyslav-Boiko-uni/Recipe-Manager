using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Categories;
using RecipeManager.Mappers;
using RecipeManager.Enums;

namespace RecipeManager.Services;

public class CategoryService : ICategoryService
{
    private readonly RecipeDbContext _dbContext;

    public CategoryService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(
        CancellationToken cancellationToken)
    {
        var categories = await _dbContext.Categories
            .ToListAsync(cancellationToken);

        return categories
            .Select(CategoryMapper.ToDto)
            .ToList();
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories
            .FindAsync(new object[] { id }, cancellationToken);

        if (category == null)
        {
            return null;
        }

        return CategoryMapper.ToDto(category);
    }

    public async Task<CategoryDto> CreateCategoryAsync(
        CreateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var category = CategoryMapper.ToModel(dto);

        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return CategoryMapper.ToDto(category);
    }
    
    public async Task<CategoryDto?> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories
            .FindAsync(new object[] { id }, cancellationToken);

        if (category == null)
        {
            return null;
        }

        CategoryMapper.UpdateModel(category, dto);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return CategoryMapper.ToDto(category);
    }
    
    public async Task<DeleteCategoryResult> DeleteCategoryAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories
            .FindAsync(new object[] { id }, cancellationToken);

        if (category == null)
        {
            return DeleteCategoryResult.NotFound;
        }

        var hasRecipes = await _dbContext.Recipes
            .AnyAsync(r => r.CategoryId == id, cancellationToken);

        if (hasRecipes)
        {
            return DeleteCategoryResult.HasRecipes;
        }

        _dbContext.Categories.Remove(category);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return DeleteCategoryResult.Deleted;
    }
}