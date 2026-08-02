using SIMS_V2.Application.DTOs.Csv;

namespace SIMS_V2.Application.Interfaces.Services;

public interface ICsvBatchProcessor
{
    Task<CsvImportResultDto> ProcessAsync(Stream csvStream, CancellationToken cancellationToken = default);
}
