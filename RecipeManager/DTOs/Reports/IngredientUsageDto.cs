namespace RecipeManager.DTOs.Reports;

public class IngredientUsageDto
{
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public int RecipeCount { get; set; }
}