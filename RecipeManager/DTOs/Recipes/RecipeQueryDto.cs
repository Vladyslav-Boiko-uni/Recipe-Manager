namespace RecipeManager.DTOs.Recipes;

public class RecipeQueryDto
{
    public string? Search { get; set; }
    public string? Ingredient { get; set; }
    public int? CategoryId { get; set; }
    public int? MaxTime { get; set; }
    public int? MinServings { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}