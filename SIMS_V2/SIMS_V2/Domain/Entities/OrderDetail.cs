using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_V2.Domain.Entities;

[Table("ORDER_DETAILS")]
public class OrderDetail
{
    [Key]
    [Column("OrderDetailID")]
    public int OrderDetailId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [Column("CourseID")]
    public int CourseId { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
    public Course? Course { get; set; }
}
