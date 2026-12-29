using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Mappers;
using RecipeManager.Results;
using RecipeManager.Enums;
using RecipeManager.Models;

namespace RecipeManager.Services;

public class RecipeService : IRecipeService
{
    private readonly RecipeDbContext _dbContext;

    public RecipeService(RecipeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<RecipeDto>> GetRecipesAsync(
        RecipeQueryDto filter)
    {
        var query = _dbContext.Recipes
            .Include(r => r.Category)
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();

            query = query.Where(r =>
                r.Name.ToLower().Contains(search) ||
                r.Description.ToLower().Contains(search));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(r =>
                r.CategoryId == filter.CategoryId.Value);
        }

        if (filter.MaxTime.HasValue)
        {
            query = query.Where(r =>
                r.PreparationTime <= filter.MaxTime.Value);
        }

        if (filter.MinServings.HasValue)
        {
            query = query.Where(r =>
                r.Servings >= filter.MinServings.Value);
        }

        var recipes = await query.ToListAsync();

        return recipes.Select(RecipeMapper.ToDto).ToList();
    }

    public async Task<RecipeDto?> GetRecipeByIdAsync(int id)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.Category)
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return null;
        }

        return RecipeMapper.ToDto(recipe);
    }

    public async Task<RecipeWriteResult> CreateRecipeAsync(
        CreateRecipeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Nazov receptu je povinny."
            };
        }

        if (dto.PreparationTime <= 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Cas pripravy musi byt vacsi ako 0."
            };
        }

        if (dto.Servings <= 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Pocet porcii musi byt vacsi ako 0."
            };
        }

        if (dto.Ingredients == null || dto.Ingredients.Count == 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Recept musi obsahovat aspon jednu ingredienciu."
            };
        }

        if (dto.Ingredients.Any(i => i == null))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Zoznam ingrediencii obsahuje neplatnu polozku."
            };
        }

        var categoryExists = await _dbContext.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.CategoryNotFound,
                Message = "Kategoria neexistuje."
            };
        }

        if (dto.Ingredients.Any(i => i.Quantity <= 0))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidQuantity,
                Message = "Mnozstvo ingrediencie musi byt vacsie ako 0."
            };
        }

        var ingredientIds = dto.Ingredients
            .Select(i => i.IngredientId)
            .ToList();

        if (ingredientIds.Count != ingredientIds.Distinct().Count())
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.DuplicateIngredient,
                Message = "Recept nesmie obsahovat duplicitne ingrediencie."
            };
        }

        var existingIngredientsCount = await _dbContext.Ingredients
            .CountAsync(i => ingredientIds.Contains(i.Id));

        if (existingIngredientsCount != ingredientIds.Count)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.IngredientNotFound,
                Message = "Jedna alebo viac ingrediencii neexistuje."
            };
        }

        var recipe = RecipeMapper.ToModel(dto);

        foreach (var ingredient in dto.Ingredients)
        {
            var recipeIngredient = new RecipeIngredient
            {
                IngredientId = ingredient.IngredientId,
                Quantity = ingredient.Quantity
            };

            recipe.RecipeIngredients.Add(recipeIngredient);
        }

        _dbContext.Recipes.Add(recipe);

        await _dbContext.SaveChangesAsync();

        var createdRecipe = await GetRecipeByIdAsync(recipe.Id);

        if (createdRecipe == null)
        {
            throw new InvalidOperationException(
                "Vytvoreny recept sa nepodarilo nacitat.");
        }

        return new RecipeWriteResult
        {
            Status = RecipeWriteStatus.Success,
            Recipe = createdRecipe,
            Message = "Recept bol uspesne vytvoreny."
        };
    }

    public async Task<RecipeWriteResult> UpdateRecipeAsync(
        int id, UpdateRecipeDto dto)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.NotFound,
                Message = "Recept neexistuje."
            };
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Nazov receptu je povinny."
            };
        }

        if (dto.PreparationTime <= 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Cas pripravy musi byt vacsi ako 0."
            };
        }

        if (dto.Servings <= 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Pocet porcii musi byt vacsi ako 0."
            };
        }

        if (dto.Ingredients == null || dto.Ingredients.Count == 0)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Recept musi obsahovat aspon jednu ingredienciu."
            };
        }

        if (dto.Ingredients.Any(i => i == null))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Zoznam ingrediencii obsahuje neplatnu polozku."
            };
        }

        var categoryExists = await _dbContext.Categories
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.CategoryNotFound,
                Message = "Kategoria neexistuje."
            };
        }

        if (dto.Ingredients.Any(i => i.Quantity <= 0))
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.InvalidQuantity,
                Message = "Mnozstvo ingrediencie musi byt vacsie ako 0."
            };
        }

        var ingredientIds = dto.Ingredients
            .Select(i => i.IngredientId)
            .ToList();

        if (ingredientIds.Count != ingredientIds.Distinct().Count())
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.DuplicateIngredient,
                Message = "Recept nesmie obsahovat duplicitne ingrediencie."
            };
        }

        var existingIngredientsCount = await _dbContext.Ingredients
            .CountAsync(i => ingredientIds.Contains(i.Id));

        if (existingIngredientsCount != ingredientIds.Count)
        {
            return new RecipeWriteResult
            {
                Status = RecipeWriteStatus.IngredientNotFound,
                Message = "Jedna alebo viac ingrediencii neexistuje."
            };
        }

        RecipeMapper.UpdateModel(recipe, dto);

        var ingredientsToRemove = recipe.RecipeIngredients
            .Where(ri => !ingredientIds.Contains(ri.IngredientId))
            .ToList();

        foreach (var ingredient in ingredientsToRemove)
        {
            recipe.RecipeIngredients.Remove(ingredient);
            _dbContext.RecipeIngredients.Remove(ingredient);
        }

        foreach (var ingredient in dto.Ingredients)
        {
            var existingIngredient = recipe.RecipeIngredients
                .FirstOrDefault(ri =>
                    ri.IngredientId == ingredient.IngredientId);

            if (existingIngredient != null)
            {
                existingIngredient.Quantity = ingredient.Quantity;
            }
            else
            {
                var recipeIngredient = new RecipeIngredient
                {
                    RecipeId = recipe.Id,
                    IngredientId = ingredient.IngredientId,
                    Quantity = ingredient.Quantity
                };

                recipe.RecipeIngredients.Add(recipeIngredient);
            }
        }

        await _dbContext.SaveChangesAsync();

        var updatedRecipe = await GetRecipeByIdAsync(recipe.Id);

        if (updatedRecipe == null)
        {
            throw new InvalidOperationException(
                "Aktualizovany recept sa nepodarilo nacitat.");
        }

        return new RecipeWriteResult
        {
            Status = RecipeWriteStatus.Success,
            Recipe = updatedRecipe,
            Message = "Recept bol uspesne aktualizovany."
        };
    }

    public async Task<bool> DeleteRecipeAsync(int id)
    {
        var recipe = await _dbContext.Recipes.FindAsync(id);

        if (recipe == null)
        {
            return false;
        }

        _dbContext.Recipes.Remove(recipe);

        await _dbContext.SaveChangesAsync();

        return true;
    }
}