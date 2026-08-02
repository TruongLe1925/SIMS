namespace SIMS_V2.Application.DTOs.Csv;

public class CsvImportResultDto
{
    public int TotalRows { get; set; }
    public int ProcessedRows { get; set; }
    public int FailedRows { get; set; }
    public List<string> Errors { get; set; } = new();
}
