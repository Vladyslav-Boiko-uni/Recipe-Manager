namespace RecipeManager.DTOs.Ingredients;

public class IngredientQueryDto
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}