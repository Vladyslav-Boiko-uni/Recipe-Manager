using RecipeManager.DTOs.Categories;
using RecipeManager.Enums;

namespace RecipeManager.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync(
        CancellationToken cancellationToken);

    Task<CategoryDto?> GetCategoryByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<CategoryDto> CreateCategoryAsync(
        CreateCategoryDto dto,
        CancellationToken cancellationToken);

    Task<CategoryDto?> UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        CancellationToken cancellationToken);

    Task<DeleteCategoryResult> DeleteCategoryAsync(
        int id,
        CancellationToken cancellationToken);
}