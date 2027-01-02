using RecipeManager.DTOs.Recipes;

namespace RecipeManager.Interfaces;

public interface IRecipeExporter
{
    string Format { get; }

    string ContentType { get; }

    Task ExportAsync(
        IEnumerable<RecipeDto> recipes,
        Stream destination,
        CancellationToken cancellationToken);
}