using System.Text;
using System.Globalization;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Interfaces;


namespace RecipeManager.Exporters;

public class CsvRecipeExporter : IRecipeExporter
{
    public string Format => "csv";

    public string ContentType => "text/csv";

    public async Task ExportAsync(
        IEnumerable<RecipeDto> recipes,
        Stream destination,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await WriteLineAsync(
            destination,
            "Id,Name,Description,Instructions,PreparationTime,Servings,CreatedAt,CategoryId,CategoryName,Ingredients",
            cancellationToken);

        foreach (var recipe in recipes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var ingredients = string.Join(
                "; ",
                recipe.Ingredients.Select(i =>
                    $"{i.Name} {i.Quantity.ToString(CultureInfo.InvariantCulture)} {i.Unit}"));

            var line = string.Join(
                ",",
                recipe.Id.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(recipe.Name),
                EscapeCsv(recipe.Description),
                EscapeCsv(recipe.Instructions),
                recipe.PreparationTime.ToString(CultureInfo.InvariantCulture),
                recipe.Servings.ToString(CultureInfo.InvariantCulture),
                recipe.CreatedAt.ToString("O", CultureInfo.InvariantCulture),
                recipe.CategoryId.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(recipe.CategoryName),
                EscapeCsv(ingredients));

            await WriteLineAsync(
                destination,
                line,
                cancellationToken);
        }

        await destination.FlushAsync(cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
    }
    
    private string EscapeCsv(string value)
    {
        var trimmedValue = value.TrimStart(' ');

        if (trimmedValue.Length > 0 &&
            (trimmedValue[0] == '=' ||
             trimmedValue[0] == '+' ||
             trimmedValue[0] == '-' ||
             trimmedValue[0] == '@' ||
             trimmedValue[0] == '\t' ||
             trimmedValue[0] == '\r' ||
             trimmedValue[0] == '\n'))
        {
            value = "'" + value;
        }

        value = value.Replace("\"", "\"\"");

        return $"\"{value}\"";
    }

    private static async Task WriteLineAsync(
        Stream destination,
        string line,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        byte[] bytes = Encoding.UTF8.GetBytes(
            line + Environment.NewLine);

        await destination.WriteAsync(
            bytes.AsMemory(),
            cancellationToken);
    }
}
