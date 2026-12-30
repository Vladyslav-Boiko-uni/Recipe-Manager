namespace RecipeManager.Interfaces;

public interface IRecipeExportService
{
    IRecipeExporter? GetExporter(string format);
}