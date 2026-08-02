using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("ROLES")]
public class Role
{
    [Key]
    [Column("RoleID")]
    public int RoleId { get; set; }

    [Column("RoleName")]
    [MaxLength(50)]
    [Required]
    public string RoleName { get; set; } = null!;

    public ICollection<User> Users { get; set; } = new List<User>();
}
