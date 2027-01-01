using Microsoft.AspNetCore.Mvc;
using RecipeManager.Interfaces;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReport(
        CancellationToken cancellationToken)
    {
        var report = await _reportService
            .GetReportAsync(cancellationToken);

        return Ok(report);
    }
}