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

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var categories = await _dbContext.Categories.ToListAsync();

        var categoryDtos = categories
            .Select(CategoryMapper.ToDto)
            .ToList();

        return categoryDtos;
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _dbContext.Categories.FindAsync(id);

        if (category == null)
        {
            return null;
        }

        return CategoryMapper.ToDto(category);
    }

    public async Task<CategoryDto> CreateCategoryAsync(
        CreateCategoryDto dto)
    {
        var category = CategoryMapper.ToModel(dto);

        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync();

        return CategoryMapper.ToDto(category);
    }
    
    public async Task<CategoryDto?> UpdateCategoryAsync(
        int id, UpdateCategoryDto dto)
    {
        var category = await _dbContext.Categories.FindAsync(id);

        if (category == null)
        {
            return null;
        }

        CategoryMapper.UpdateModel(category, dto);

        await _dbContext.SaveChangesAsync();

        return CategoryMapper.ToDto(category);
    }
    
    public async Task<DeleteCategoryResult> DeleteCategoryAsync(int id)
    {
        var category = await _dbContext.Categories.FindAsync(id);

        if (category == null)
        {
            return DeleteCategoryResult.NotFound;
        }

        var hasRecipes = await _dbContext.Recipes
            .AnyAsync(r => r.CategoryId == id);

        if (hasRecipes)
        {
            return DeleteCategoryResult.HasRecipes;
        }

        _dbContext.Categories.Remove(category);

        await _dbContext.SaveChangesAsync();

        return DeleteCategoryResult.Deleted;
    }
}