namespace RecipeManager.DTOs.Reports;

public class RecipeSummaryDto
{
    public int TotalRecipes { get; set; }
    public int TotalCategories { get; set; }
    public int TotalIngredients { get; set; }
    public double AveragePreparationTime { get; set; }
}