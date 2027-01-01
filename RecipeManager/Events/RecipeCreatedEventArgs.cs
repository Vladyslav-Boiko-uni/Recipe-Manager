namespace RecipeManager.Events;

public class RecipeCreatedEventArgs : EventArgs
{
    public int RecipeId { get; }
    public string RecipeName { get; }
    public int CategoryId { get; }
    public DateTime CreatedAt { get; }

    public RecipeCreatedEventArgs(
        int recipeId,
        string recipeName,
        int categoryId,
        DateTime createdAt)
    {
        RecipeId = recipeId;
        RecipeName = recipeName;
        CategoryId = categoryId;
        CreatedAt = createdAt;
    }
}