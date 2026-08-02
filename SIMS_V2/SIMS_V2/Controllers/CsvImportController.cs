using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS_V2.Application.Interfaces.Services;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "Admin,ADMIN")]
public class CsvImportController(ICsvImportService csvImportService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile? csvFile, CancellationToken cancellationToken)
    {
        if (csvFile is null || csvFile.Length == 0)
        {
            return Json(new { succeeded = false, message = "Please select a CSV file." });
        }

        await using var stream = csvFile.OpenReadStream();
        var result = await csvImportService.ImportAsync(stream, cancellationToken);

        return Json(new
        {
            succeeded = result.FailedRows == 0,
            totalRows = result.TotalRows,
            processedRows = result.ProcessedRows,
            failedRows = result.FailedRows,
            errors = result.Errors
        });
    }
}
