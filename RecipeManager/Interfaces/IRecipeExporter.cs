using RecipeManager.DTOs.Recipes;

namespace RecipeManager.Interfaces;

public interface IRecipeExporter
{
    string Format { get; }

    string ContentType { get; }

    byte[] Export(
        IEnumerable<RecipeDto> recipes,
        CancellationToken cancellationToken);
}