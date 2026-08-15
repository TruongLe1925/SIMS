using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("ENROLLMENTS")]
public class Enrollment
{
    [Key]
    [Column("EnrollmentID")]
    public int EnrollmentId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("ClassID")]
    public int ClassId { get; set; }

    [Column("EnrollmentDate")]
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    [Column("Grade")]
    public double? Grade { get; set; }

    [Column("Status")]
    [MaxLength(20)]
    public string? Status { get; set; } = "Enrolled";

    public Student? Student { get; set; }
    public CourseClass? Class { get; set; }
}
