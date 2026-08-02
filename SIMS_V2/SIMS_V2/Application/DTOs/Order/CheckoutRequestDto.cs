using System.ComponentModel.DataAnnotations;

namespace SIMS_V2.Application.DTOs.Order;

public class CheckoutRequestDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [MinLength(1)]
    public List<int> CourseIds { get; set; } = new();
}
