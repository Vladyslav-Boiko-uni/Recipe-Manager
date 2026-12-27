using RecipeManager.DTOs.Categories;
using RecipeManager.Enums;

namespace RecipeManager.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();

    Task<CategoryDto?> GetCategoryByIdAsync(int id);

    Task<CategoryDto> CreateCategoryAsync(
        CreateCategoryDto dto);

    Task<CategoryDto?> UpdateCategoryAsync(
        int id, UpdateCategoryDto dto);

    Task<DeleteCategoryResult> DeleteCategoryAsync(int id);
}