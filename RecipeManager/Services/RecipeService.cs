using Microsoft.EntityFrameworkCore;
using RecipeManager.Data;
using RecipeManager.Interfaces;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Mappers;
using RecipeManager.Results;
using RecipeManager.Enums;
using RecipeManager.Models;
using RecipeManager.Helpers;
using RecipeManager.Events;

namespace RecipeManager.Services;

public class RecipeService : IRecipeService
{
    private readonly RecipeDbContext _dbContext;
    private readonly ILogger<RecipeService> _logger;

    public event EventHandler<RecipeCreatedEventArgs>? RecipeCreated;

    public RecipeService(
        RecipeDbContext dbContext,
        ILogger<RecipeService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<PagedResult<RecipeDto>> GetRecipesAsync(
        RecipeQueryDto filter,
        CancellationToken cancellationToken)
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
                r.Description.ToLower().Contains(search) ||
                r.RecipeIngredients.Any(ri =>
                    ri.Ingredient != null &&
                    ri.Ingredient.Name.ToLower().Contains(search)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Ingredient))
        {
            var ingredient = filter.Ingredient.Trim().ToLower();

            query = query.Where(r =>
                r.RecipeIngredients.Any(ri =>
                    ri.Ingredient != null &&
                    ri.Ingredient.Name.ToLower().Contains(ingredient)));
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

        var totalCount = await query.CountAsync(cancellationToken);

        var sortBy = filter.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<Recipe> orderedQuery;

        switch (sortBy)
        {
            case "name":
                orderedQuery = filter.Descending
                    ? query.OrderByDescending(r => r.Name)
                    : query.OrderBy(r => r.Name);
                break;

            case "time":
                orderedQuery = filter.Descending
                    ? query.OrderByDescending(r => r.PreparationTime)
                    : query.OrderBy(r => r.PreparationTime);
                break;

            case "servings":
                orderedQuery = filter.Descending
                    ? query.OrderByDescending(r => r.Servings)
                    : query.OrderBy(r => r.Servings);
                break;

            case "created":
                orderedQuery = filter.Descending
                    ? query.OrderByDescending(r => r.CreatedAt)
                    : query.OrderBy(r => r.CreatedAt);
                break;

            default:
                orderedQuery = query.OrderBy(r => r.Id);
                break;
        }

        orderedQuery = orderedQuery.ThenBy(r => r.Id);

        var skip = (long)(filter.Page - 1) * filter.PageSize;

        var recipes = skip >= totalCount
            ? new List<Recipe>()
            : await orderedQuery
                .Skip((int)skip)
                .Take(filter.PageSize)
                .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            (double)totalCount / filter.PageSize);

        return new PagedResult<RecipeDto>
        {
            Items = recipes.Select(RecipeMapper.ToDto).ToList(),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<RecipeDto?> GetRecipeByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.Category)
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(
                r => r.Id == id, cancellationToken);

        if (recipe == null)
        {
            return null;
        }

        return RecipeMapper.ToDto(recipe);
    }
    
    public async Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        GetScaledRecipeAsync(
            int id,
            int servings,
            CancellationToken cancellationToken)
    {
        if (servings <= 0)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Pocet porcii musi byt vacsi ako 0."
            };
        }

        var recipe = await GetRecipeByIdAsync(id, cancellationToken);

        if (recipe == null)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.NotFound,
                Message = "Recept neexistuje."
            };
        }
        
        if (recipe.Servings == servings)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.Success,
                Data = recipe,
                Message = "Pocet porcii zostal nezmeneny."
            };
        }

        try
        {
            decimal factor = IngredientScaler.CalculateFactor(
                recipe.Servings, servings);

            foreach (var ingredient in recipe.Ingredients)
            {
                ingredient.Quantity = IngredientScaler.ScaleQuantity(
                    ingredient.Quantity, factor);
            }

            recipe.Servings = servings;

            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.Success,
                Data = recipe,
                Message = "Recept bol uspesne prepocitany."
            };
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = ex.Message
            };
        }
        catch (InvalidOperationException ex)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = ex.Message
            };
        }
        catch (OverflowException)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Prepocitane mnozstvo je prilis velke."
            };
        }
    }
    
    public async Task<OperationResult<RecipeWriteStatus, RecipeDto>>
    UpdateRecipeServingsAsync(
        int id,
        UpdateRecipeServingsDto dto,
        CancellationToken cancellationToken)
{
    if (dto.Servings <= 0)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.InvalidData,
            Message = "Pocet porcii musi byt vacsi ako 0."
        };
    }

    var recipe = await _dbContext.Recipes
        .Include(r => r.Category)
        .Include(r => r.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    if (recipe == null)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.NotFound,
            Message = "Recept neexistuje."
        };
    }

    if (recipe.Servings == dto.Servings)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.Success,
            Data = RecipeMapper.ToDto(recipe),
            Message = "Pocet porcii zostal nezmeneny."
        };
    }

    var scaledQuantities = new Dictionary<int, decimal>();
    

    try
    {
        decimal factor = IngredientScaler.CalculateFactor(
            recipe.Servings, dto.Servings);

        foreach (var ingredient in recipe.RecipeIngredients)
        {
            decimal newQuantity = IngredientScaler.ScaleQuantity(
                ingredient.Quantity, factor);

            scaledQuantities.Add(
                ingredient.IngredientId, newQuantity);
        }
    }
    catch (ArgumentOutOfRangeException ex)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.InvalidData,
            Message = ex.Message
        };
    }
    catch (InvalidOperationException ex)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.InvalidData,
            Message = ex.Message
        };
    }
    catch (OverflowException)
    {
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.InvalidData,
            Message = "Prepocitane mnozstvo je prilis velke."
        };
    }
    

    cancellationToken.ThrowIfCancellationRequested();

    foreach (var ingredient in recipe.RecipeIngredients)
    {
        ingredient.Quantity =
            scaledQuantities[ingredient.IngredientId];
    }

    recipe.Servings = dto.Servings;

    await _dbContext.SaveChangesAsync(cancellationToken);

    return new OperationResult<RecipeWriteStatus, RecipeDto>
    {
        Status = RecipeWriteStatus.Success,
        Data = RecipeMapper.ToDto(recipe),
        Message = "Pocet porcii bol uspesne aktualizovany."
    };
}

    public async Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        CreateRecipeAsync(
            CreateRecipeDto dto,
            CancellationToken cancellationToken)
    {
        var validationResult = await ValidateRecipeAsync(
            dto.Name,
            dto.Instructions,
            dto.PreparationTime,
            dto.Servings,
            dto.CategoryId,
            dto.Ingredients,
            cancellationToken);

        if (validationResult != null)
        {
            return validationResult;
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

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        OnRecipeCreated(recipe);

        var createdRecipe = await GetRecipeByIdAsync(
            recipe.Id, cancellationToken);

        if (createdRecipe == null)
        {
            throw new InvalidOperationException(
                "Vytvoreny recept sa nepodarilo nacitat.");
        }

        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.Success,
            Data = createdRecipe,
            Message = "Recept bol uspesne vytvoreny."
        };
    }

    public async Task<OperationResult<RecipeWriteStatus, RecipeDto>>
        UpdateRecipeAsync(
            int id,
            UpdateRecipeDto dto,
            CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(
                r => r.Id == id, cancellationToken);

        if (recipe == null)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.NotFound,
                Message = "Recept neexistuje."
            };
        }
        
        if (recipe.Servings != dto.Servings)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Pocet porcii je mozne zmenit iba prostrednictvom PATCH endpointu /api/recipes/{id}/servings."
            };
        }

        var validationResult = await ValidateRecipeAsync(
            dto.Name,
            dto.Instructions,
            dto.PreparationTime,
            dto.Servings,
            dto.CategoryId,
            dto.Ingredients,
            cancellationToken);

        if (validationResult != null)
        {
            return validationResult;
        }

        var ingredientIds = dto.Ingredients
            .Select(i => i.IngredientId)
            .ToList();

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

        await _dbContext.SaveChangesAsync(cancellationToken);

        var updatedRecipe = await GetRecipeByIdAsync(
            recipe.Id, cancellationToken);

        if (updatedRecipe == null)
        {
            throw new InvalidOperationException(
                "Aktualizovany recept sa nepodarilo nacitat.");
        }

        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.Success,
            Data = updatedRecipe,
            Message = "Recept bol uspesne aktualizovany."
        };
    }
    
    public async Task<OperationResult<RecipeWriteStatus, RecipeDto>> AddIngredientAsync(
    int id,
    RecipeIngredientInputDto dto,
    CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    
        if (recipe == null)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.NotFound,
                Message = "Recept neexistuje."
            };
        }
    
        if (!IngredientQuantityValidator.IsValid(dto.Quantity))
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidQuantity,
                Message = "Mnozstvo ingrediencie musi byt od 0.01 do 99999999.99 a moze mat najviac dve desatinne miesta."
            };
        }
    
        var ingredientExists = await _dbContext.Ingredients
            .AnyAsync(i => i.Id == dto.IngredientId, cancellationToken);
    
        if (!ingredientExists)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.IngredientNotFound,
                Message = "Ingrediencia neexistuje."
            };
        }
    
        var ingredientAlreadyExists = recipe.RecipeIngredients
            .Any(ri => ri.IngredientId == dto.IngredientId);
    
        if (ingredientAlreadyExists)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.DuplicateIngredient,
                Message = "Recept uz obsahuje tuto ingredienciu."
            };
        }
    
        var recipeIngredient = new RecipeIngredient
        {
            RecipeId = recipe.Id,
            IngredientId = dto.IngredientId,
            Quantity = dto.Quantity
        };
    
        recipe.RecipeIngredients.Add(recipeIngredient);
    
        await _dbContext.SaveChangesAsync(cancellationToken);
    
        var updatedRecipe = await GetRecipeByIdAsync(
            recipe.Id, cancellationToken);
    
        if (updatedRecipe == null)
        {
            throw new InvalidOperationException(
                "Aktualizovany recept sa nepodarilo nacitat.");
        }
    
        return new OperationResult<RecipeWriteStatus, RecipeDto>
        {
            Status = RecipeWriteStatus.Success,
            Data = updatedRecipe,
            Message = "Ingrediencia bola uspesne pridana do receptu."
        };
    }

    public async Task<bool> DeleteRecipeAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var recipe = await _dbContext.Recipes
            .FindAsync(new object[] { id }, cancellationToken);

        if (recipe == null)
        {
            return false;
        }

        _dbContext.Recipes.Remove(recipe);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
    
    private void OnRecipeCreated(Recipe recipe)
    {
        var handlers = RecipeCreated;

        if (handlers == null)
            return;

        var eventArgs = new RecipeCreatedEventArgs(
            recipe.Id,
            recipe.Name,
            recipe.CategoryId,
            recipe.CreatedAt);

        foreach (EventHandler<RecipeCreatedEventArgs> handler
                 in handlers.GetInvocationList())
        {
            try
            {
                handler(this, eventArgs);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "RecipeCreated handler failed for recipe {RecipeId}.",
                    recipe.Id);
            }
        }
    }

    private async Task<OperationResult<RecipeWriteStatus, RecipeDto>?>
        ValidateRecipeAsync(
            string name,
            string instructions,
            int preparationTime,
            int servings,
            int categoryId,
            List<RecipeIngredientInputDto>? ingredients,
            CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Nazov receptu je povinny."
            };
        }
        
        if (string.IsNullOrWhiteSpace(instructions))
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Postup pripravy je povinny."
            };
        }

        if (preparationTime <= 0)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Cas pripravy musi byt vacsi ako 0."
            };
        }

        if (servings <= 0)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Pocet porcii musi byt vacsi ako 0."
            };
        }

        if (ingredients == null || ingredients.Count == 0)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Recept musi obsahovat aspon jednu ingredienciu."
            };
        }

        if (ingredients.Any(i => i == null))
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidData,
                Message = "Zoznam ingrediencii obsahuje neplatnu polozku."
            };
        }

        var categoryExists = await _dbContext.Categories
            .AnyAsync(c => c.Id == categoryId, cancellationToken);

        if (!categoryExists)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.CategoryNotFound,
                Message = "Kategoria neexistuje."
            };
        }

        if (ingredients.Any(i =>
                !IngredientQuantityValidator.IsValid(i.Quantity)))
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.InvalidQuantity,
                Message = "Mnozstvo ingrediencie musi byt od 0.01 do 99999999.99 a moze mat najviac dve desatinne miesta."
            };
        }

        var ingredientIds = ingredients
            .Select(i => i.IngredientId)
            .ToList();

        if (ingredientIds.Count != ingredientIds.Distinct().Count())
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.DuplicateIngredient,
                Message = "Recept nesmie obsahovat duplicitne ingrediencie."
            };
        }

        var existingIngredientsCount = await _dbContext.Ingredients
            .CountAsync(
                i => ingredientIds.Contains(i.Id),
                cancellationToken);

        if (existingIngredientsCount != ingredientIds.Count)
        {
            return new OperationResult<RecipeWriteStatus, RecipeDto>
            {
                Status = RecipeWriteStatus.IngredientNotFound,
                Message = "Jedna alebo viac ingrediencii neexistuje."
            };
        }

        return null;
    }

    public async Task<List<RecipeDto>> GetAllRecipesAsync(
        CancellationToken cancellationToken)
    {
        var recipes = await _dbContext.Recipes
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .OrderBy(r => r.Id)
            .ToListAsync(cancellationToken);

        return recipes.Select(RecipeMapper.ToDto).ToList();
    }
    
    
}