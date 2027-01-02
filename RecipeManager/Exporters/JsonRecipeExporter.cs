using System.Text.Json;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Interfaces;

namespace RecipeManager.Exporters;

public class JsonRecipeExporter : IRecipeExporter
{
    public string Format => "json";

    public string ContentType => "application/json";

    public async Task ExportAsync(
        IEnumerable<RecipeDto> recipes,
        Stream destination,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await JsonSerializer.SerializeAsync(
            destination,
            recipes,
            options,
            cancellationToken);

        await destination.FlushAsync(cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
    }
}