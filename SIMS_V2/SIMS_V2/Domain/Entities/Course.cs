using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("COURSES")]
public class Course
{
    [Key]
    [Column("CourseID")]
    public int CourseId { get; set; }

    [Column("CourseName")]
    [MaxLength(100)]
    [Required]
    public string CourseName { get; set; } = null!;

    [Column("Credits")]
    public int Credits { get; set; }

    [Column("Price", TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column("ProgramID")]
    public int ProgramId { get; set; }

    public AcademicProgram? Program { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<CourseClass> Classes { get; set; } = new List<CourseClass>();
}
