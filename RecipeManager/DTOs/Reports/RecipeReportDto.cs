namespace RecipeManager.DTOs.Reports;

public class RecipeReportDto
{
    public RecipeSummaryDto Summary { get; set; } = new();
    public List<CategoryStatisticsDto> CategoryStatistics { get; set; } = new();
    public List<IngredientUsageDto> IngredientUsage { get; set; } = new();
}