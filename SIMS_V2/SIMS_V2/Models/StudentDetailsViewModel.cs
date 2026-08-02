using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Models;

public class StudentDetailsViewModel
{
    public Student Student { get; set; } = null!;
    public string? ProgramName { get; set; }
    public List<StudentCourseDetailViewModel> EnrolledCourses { get; set; } = new();
    public bool OnlyEnrolledFilter { get; set; }
    public decimal TotalRegisteredTuition { get; set; }
    public decimal TotalDisplayedTuition { get; set; }
}

public class StudentCourseDetailViewModel
{
    public int StudentCourseId { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public decimal Price { get; set; }
    public string Semester { get; set; } = string.Empty;
    public double? Grade { get; set; }
    public string? Status { get; set; }
}
