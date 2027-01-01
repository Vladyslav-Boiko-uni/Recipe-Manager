using System.Text.Json;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Interfaces;

namespace RecipeManager.Exporters;

public class JsonRecipeExporter : IRecipeExporter
{
    public string Format => "json";

    public string ContentType => "application/json";

    public byte[] Export(
        IEnumerable<RecipeDto> recipes,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var content = JsonSerializer.SerializeToUtf8Bytes(
            recipes, options);

        cancellationToken.ThrowIfCancellationRequested();

        return content;
    }
}