using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("INSTRUCTORS")]
public class Instructor
{
    [Key]
    [Column("InstructorID")]
    public int InstructorId { get; set; }

    [Column("FirstName")]
    [MaxLength(50)]
    [Required]
    public string FirstName { get; set; } = null!;

    [Column("LastName")]
    [MaxLength(50)]
    [Required]
    public string LastName { get; set; } = null!;

    [Column("Email")]
    [MaxLength(100)]
    [Required]
    public string Email { get; set; } = null!;

    [Column("Department")]
    [MaxLength(100)]
    public string? Department { get; set; }

    [Column("UserID")]
    public int? UserId { get; set; }

    public User? User { get; set; }
    public ICollection<CourseClass> Classes { get; set; } = new List<CourseClass>();
}
