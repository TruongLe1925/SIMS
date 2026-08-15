using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS_V2.Application.DTOs.Order;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Controllers;

[Authorize(Roles = "User,Student")]
public class CartAndOrderController(IUnitOfWork unitOfWork, IOrderService orderService) : Controller
{
    private const string CartSessionKey = "SIMS_CART";

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(int courseId)
    {
        var cart = GetCart();
        if (!cart.Contains(courseId))
        {
            cart.Add(courseId);
            SaveCart(cart);
        }

        return Json(new { succeeded = true, count = cart.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int courseId)
    {
        var cart = GetCart();
        cart.Remove(courseId);
        SaveCart(cart);

        return Json(new { succeeded = true, count = cart.Count });
    }

    [HttpGet]
    public async Task<IActionResult> ViewCart(CancellationToken cancellationToken)
    {
        var cart = GetCart();
        var courses = cart.Count == 0
            ? new List<Course>()
            : (await unitOfWork.Courses.FindAsync(c => cart.Contains(c.CourseId), cancellationToken)).ToList();

        ViewBag.Total = courses.Sum(c => c.Price);
        return View(courses);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        var cart = GetCart();
        if (cart.Count == 0)
        {
            TempData["Error"] = "Cart is empty.";
            return RedirectToAction(nameof(ViewCart));
        }

        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdText, out var userId))
        {
            return Challenge();
        }

        var student = await unitOfWork.Students.GetByUserIdAsync(userId, cancellationToken);
        if (student is null)
        {
            TempData["Error"] = "Student profile was not found.";
            return RedirectToAction(nameof(ViewCart));
        }

        var checkout = await orderService.CheckoutAsync(new CheckoutRequestDto
        {
            StudentId = student.StudentId,
            CourseIds = cart
        }, cancellationToken);

        if (!checkout.Succeeded || checkout.OrderId is null)
        {
            TempData["Error"] = checkout.Message;
            return RedirectToAction(nameof(ViewCart));
        }

        SaveCart([]);
        TempData["Success"] = checkout.Message;
        return RedirectToAction("Index", "Payment", new { orderId = checkout.OrderId.Value });
    }

    private List<int> GetCart()
    {
        var json = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<int>();
        }

        return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
    }

    private void SaveCart(List<int> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }
}
