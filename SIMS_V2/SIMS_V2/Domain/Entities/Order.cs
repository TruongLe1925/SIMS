using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("ORDERS")]
public class Order
{
    [Key]
    [Column("OrderID")]
    public int OrderId { get; set; }

    [Column("StudentID")]
    public int StudentId { get; set; }

    [Column("OrderDate")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Column("TotalAmount", TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Column("OrderStatus")]
    [MaxLength(50)]
    [Required]
    public string OrderStatus { get; set; } = null!;

    public Student? Student { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
