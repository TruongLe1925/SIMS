using SIMS_V2.Application.DTOs.Csv;
using SIMS_V2.Application.Interfaces.Services;

namespace SIMS_V2.Application.Services;

public class CsvImportService(ICsvBatchProcessor csvBatchProcessor) : ICsvImportService
{
    public Task<CsvImportResultDto> ImportAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        return csvBatchProcessor.ProcessAsync(csvStream, cancellationToken);
    }
}
