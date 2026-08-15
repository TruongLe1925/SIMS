using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("CLASSES")]
public class CourseClass
{
    [Key]
    [Column("ClassID")]
    public int ClassId { get; set; }

    [Column("ClassCode")]
    [MaxLength(20)]
    [Required]
    public string ClassCode { get; set; } = null!;

    [Column("CourseID")]
    public int CourseId { get; set; }

    [Column("InstructorID")]
    public int InstructorId { get; set; }

    [Column("Semester")]
    [MaxLength(20)]
    [Required]
    public string Semester { get; set; } = null!;

    [Column("MaxCapacity")]
    public int? MaxCapacity { get; set; }

    public Course? Course { get; set; }
    public Instructor? Instructor { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
