using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("USERS")]
public class User
{
    [Key]
    [Column("UserID")]
    public int UserId { get; set; }

    [Column("Username")]
    [MaxLength(50)]
    [Required]
    public string Username { get; set; } = null!;

    [Column("PasswordHash")]
    [MaxLength(255)]
    [Required]
    public string PasswordHash { get; set; } = null!;

    [Column("Email")]
    [MaxLength(100)]
    [Required]
    public string Email { get; set; } = null!;

    [Column("RoleID")]
    public int RoleId { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    public Role? Role { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
