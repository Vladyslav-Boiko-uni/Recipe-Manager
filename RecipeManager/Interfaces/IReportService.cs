using RecipeManager.DTOs.Reports;

namespace RecipeManager.Interfaces;

public interface IReportService
{
    Task<RecipeReportDto> GetReportAsync(
        CancellationToken cancellationToken);
}