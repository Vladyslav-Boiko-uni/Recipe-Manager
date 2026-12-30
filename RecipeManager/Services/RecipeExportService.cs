using RecipeManager.Interfaces;

namespace RecipeManager.Services;

public class RecipeExportService : IRecipeExportService
{
    private readonly IEnumerable<IRecipeExporter> _exporters;

    public RecipeExportService(IEnumerable<IRecipeExporter> exporters)
    {
        _exporters = exporters;
    }

    public IRecipeExporter? GetExporter(string format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return null;
        }

        var normalizedFormat = format.Trim().ToLowerInvariant();

        return _exporters.FirstOrDefault(e =>
            e.Format == normalizedFormat);
    }
}