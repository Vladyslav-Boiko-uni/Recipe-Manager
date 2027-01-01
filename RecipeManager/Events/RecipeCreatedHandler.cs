namespace RecipeManager.Events;

public class RecipeCreatedHandler
{
    private readonly ILogger<RecipeCreatedHandler> _logger;

    public RecipeCreatedHandler(
        ILogger<RecipeCreatedHandler> logger)
    {
        _logger = logger;
    }

    public void Handle(
        object? sender,
        RecipeCreatedEventArgs e)
    {
        _logger.LogInformation(
            "Recipe created: ID={RecipeId}, Name={RecipeName}, CategoryId={CategoryId}, CreatedAt={CreatedAt:O}",
            e.RecipeId,
            e.RecipeName,
            e.CategoryId,
            e.CreatedAt);
    }
}