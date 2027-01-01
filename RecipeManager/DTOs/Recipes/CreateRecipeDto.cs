namespace RecipeManager.DTOs.Recipes;

public class CreateRecipeDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int PreparationTime { get; set; }
    public int Servings { get; set; }
    public int CategoryId { get; set; }

    public List<RecipeIngredientInputDto> Ingredients { get; set; } = new();
}