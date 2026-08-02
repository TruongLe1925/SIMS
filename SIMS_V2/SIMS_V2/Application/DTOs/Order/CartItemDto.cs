namespace SIMS_V2.Application.DTOs.Order;

public class CartItemDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
}
