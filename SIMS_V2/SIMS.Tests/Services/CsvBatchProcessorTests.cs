using System.Text;
using FluentAssertions;
using Moq;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS.Tests.Services;

public class CsvBatchProcessorTests
{
    [Fact]
    public async Task ProcessAsync_ShouldProcessValidStream()
    {
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var programRepoMock = new Mock<IGenericRepository<AcademicProgram>>();
        var courseRepoMock = new Mock<ICourseRepository>();

        unitOfWorkMock.SetupGet(x => x.AcademicPrograms).Returns(programRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.Courses).Returns(courseRepoMock.Object);
        unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        programRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AcademicProgram { ProgramId = 1, ProgramName = "HND" });

        courseRepoMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Course, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>());

        courseRepoMock.Setup(x => x.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var processor = new CsvBatchProcessor(unitOfWorkMock.Object);
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("CourseName,Credits,Price,ProgramID\nMath,15,200.50,1"));

        var result = await processor.ProcessAsync(stream);

        result.TotalRows.Should().Be(1);
        result.ProcessedRows.Should().Be(1);
        result.FailedRows.Should().Be(0);
        courseRepoMock.Verify(x => x.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProcessAsync_ShouldCollectErrors_ForMalformedCsvRows()
    {
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var programRepoMock = new Mock<IGenericRepository<AcademicProgram>>();
        var courseRepoMock = new Mock<ICourseRepository>();

        unitOfWorkMock.SetupGet(x => x.AcademicPrograms).Returns(programRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.Courses).Returns(courseRepoMock.Object);
        unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        programRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AcademicProgram?)null);

        courseRepoMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Course, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>());

        var processor = new CsvBatchProcessor(unitOfWorkMock.Object);
        var csv = "CourseName,Credits,Price,ProgramID\nOnlyOneColumn\nCourseA,abc,120.5,1\nCourseB,15,220.1,999";
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        var result = await processor.ProcessAsync(stream);

        result.TotalRows.Should().Be(3);
        result.ProcessedRows.Should().Be(0);
        result.FailedRows.Should().Be(3);
        result.Errors.Should().Contain(e => e.Contains("malformed CSV row"));
        result.Errors.Should().Contain(e => e.Contains("invalid data types"));
        result.Errors.Should().Contain(e => e.Contains("ProgramID 999 not found"));
    }
}
