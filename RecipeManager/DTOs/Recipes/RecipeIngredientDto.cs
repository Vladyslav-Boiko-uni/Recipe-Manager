namespace RecipeManager.DTOs.Recipes;

public class RecipeIngredientDto
{
    public int IngredientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}