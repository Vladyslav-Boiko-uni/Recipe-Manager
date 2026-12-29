namespace RecipeManager.DTOs.Recipes;

public class RecipeQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? MaxTime { get; set; }
    public int? MinServings { get; set; }
}