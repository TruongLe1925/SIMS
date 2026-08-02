using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("STUDENT_COURSES")]
public class StudentCourse
{
    [Key]
    [Column("StudentCourseID")]
    public int StudentCourseId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("CourseID")]
    public int CourseId { get; set; }

    [Column("Semester")]
    [MaxLength(20)]
    [Required]
    public string Semester { get; set; } = null!;

    [Column("Grade")]
    public double? Grade { get; set; }

    [Column("Status")]
    [MaxLength(20)]
    public string? Status { get; set; }

    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
