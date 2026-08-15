using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("PAYMENTS")]
public class Payment
{
    [Key]
    [Column("PaymentID")]
    public int PaymentId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [Column("PaymentDate")]
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    [Column("PaymentMethod")]
    [MaxLength(50)]
    [Required]
    public string PaymentMethod { get; set; } = null!;

    [Column("AmountPaid", TypeName = "decimal(18,2)")]
    public decimal AmountPaid { get; set; }

    [Column("PaymentStatus")]
    [MaxLength(50)]
    [Required]
    public string PaymentStatus { get; set; } = null!;

    public Order? Order { get; set; }
}
    