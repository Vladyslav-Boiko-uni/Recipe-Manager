using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.Models;

namespace RecipeManager.Services;

public class CategoryService : ICategoryService
{
    private readonly RecipeDbContext _dbContext;

    public CategoryService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

   
    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _dbContext.Categories.ToListAsync();
    }

   
    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _dbContext.Categories.FindAsync(id);
    }

    
    public async Task<Category> CreateCategoryAsync(Category category)
    {
        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync();

        return category;
    }
}