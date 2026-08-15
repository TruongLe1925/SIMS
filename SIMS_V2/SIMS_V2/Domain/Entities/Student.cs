using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("STUDENTS")]
public class Student
{
    [Key]
    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("FirstName")]
    [MaxLength(50)]
    [Required]
    public string FirstName { get; set; } = null!;

    [Column("LastName")]
    [MaxLength(50)]
    [Required]
    public string LastName { get; set; } = null!;

    [Column("DateOfBirth")]
    public DateTime? DateOfBirth { get; set; }

    [Column("Address")]
    [MaxLength(255)]
    public string? Address { get; set; }

    [Column("ProgramID")]
    public int ProgramId { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    public AcademicProgram? Program { get; set; }
    public User? User { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
