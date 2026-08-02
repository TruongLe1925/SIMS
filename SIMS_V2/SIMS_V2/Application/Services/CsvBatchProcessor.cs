using System.Globalization;
using SIMS_V2.Application.DTOs.Csv;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Services;

public class CsvBatchProcessor(IUnitOfWork unitOfWork) : ICsvBatchProcessor
{
    public async Task<CsvImportResultDto> ProcessAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        var result = new CsvImportResultDto();

        using var reader = new StreamReader(csvStream);
        var header = await reader.ReadLineAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(header))
        {
            result.Errors.Add("CSV header is missing.");
            return result;
        }

        var lineNumber = 1;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line is null)
            {
                break;
            }

            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            result.TotalRows++;
            var parts = line.Split(',');
            if (parts.Length < 4)
            {
                result.FailedRows++;
                result.Errors.Add($"Line {lineNumber}: malformed CSV row.");
                continue;
            }

            var courseName = parts[0].Trim();
            var creditsText = parts[1].Trim();
            var priceText = parts[2].Trim();
            var programIdText = parts[3].Trim();

            if (string.IsNullOrWhiteSpace(courseName)
                || !int.TryParse(creditsText, out var credits)
                || !decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price)
                || !int.TryParse(programIdText, out var programId))
            {
                result.FailedRows++;
                result.Errors.Add($"Line {lineNumber}: invalid data types.");
                continue;
            }

            var program = await unitOfWork.AcademicPrograms.GetByIdAsync(programId, cancellationToken);
            if (program is null)
            {
                result.FailedRows++;
                result.Errors.Add($"Line {lineNumber}: ProgramID {programId} not found.");
                continue;
            }

            var existing = await unitOfWork.Courses.FindAsync(c => c.CourseName == courseName && c.ProgramId == programId, cancellationToken);
            var course = existing.FirstOrDefault();
            if (course is null)
            {
                await unitOfWork.Courses.AddAsync(new Course
                {
                    CourseName = courseName,
                    Credits = credits,
                    Price = price,
                    ProgramId = programId
                }, cancellationToken);
            }
            else
            {
                course.Credits = credits;
                course.Price = price;
                unitOfWork.Courses.Update(course);
            }

            result.ProcessedRows++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return result;
    }
}
