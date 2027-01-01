using System.Text;
using System.Globalization;
using RecipeManager.DTOs.Recipes;
using RecipeManager.Interfaces;

namespace RecipeManager.Exporters;

public class CsvRecipeExporter : IRecipeExporter
{
    public string Format => "csv";

    public string ContentType => "text/csv";

    public byte[] Export(
        IEnumerable<RecipeDto> recipes,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var builder = new StringBuilder();

        builder.AppendLine("Id,Name,Description,Instructions,PreparationTime,Servings,CreatedAt,CategoryId,CategoryName,Ingredients");

        foreach (var recipe in recipes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            var ingredients = string.Join("; ",
                recipe.Ingredients.Select(i =>
                    $"{i.Name} {i.Quantity.ToString(CultureInfo.InvariantCulture)} {i.Unit}"));

            var row = string.Join(",",
                recipe.Id.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(recipe.Name),
                EscapeCsv(recipe.Description),
                EscapeCsv(recipe.Instructions),
                recipe.PreparationTime.ToString(CultureInfo.InvariantCulture),
                recipe.Servings.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(recipe.CreatedAt.ToString("O", CultureInfo.InvariantCulture)),
                recipe.CategoryId.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(recipe.CategoryName),
                EscapeCsv(ingredients));

            builder.AppendLine(row);
        }

        cancellationToken.ThrowIfCancellationRequested();

        var content = Encoding.UTF8.GetBytes(
            builder.ToString());

        cancellationToken.ThrowIfCancellationRequested();

        return content;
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
}