using SIMS_V2.Application.DTOs.Csv;

namespace SIMS_V2.Application.Interfaces.Services;

public interface ICsvImportService
{
    Task<CsvImportResultDto> ImportAsync(Stream csvStream, CancellationToken cancellationToken = default);
}
