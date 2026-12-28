using RecipeManager.DTOs.Recipes;
using RecipeManager.Enums;

namespace RecipeManager.Results;

public class RecipeWriteResult
{
    public RecipeWriteStatus Status { get; set; }
    public RecipeDto? Recipe { get; set; }
    public string Message { get; set; } = string.Empty;
}