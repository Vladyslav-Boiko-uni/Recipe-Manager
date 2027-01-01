namespace RecipeManager.DTOs.Reports;

public class CategoryStatisticsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int RecipeCount { get; set; }
}