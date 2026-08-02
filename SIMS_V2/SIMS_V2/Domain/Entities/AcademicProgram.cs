using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("ACADEMIC_PROGRAMS")]
public class AcademicProgram
{
    [Key]
    [Column("ProgramID")]
    public int ProgramId { get; set; }

    [Column("ProgramName")]
    [MaxLength(100)]
    [Required]
    public string ProgramName { get; set; } = null!;

    [Column("Description")]
    public string? Description { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
