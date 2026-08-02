using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS_V2.Application.DTOs.Payment;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;

namespace SIMS_V2.Controllers;

[Authorize]
public class PaymentController(IOrderRepository orderRepository, IPaymentService paymentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int orderId, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderWithDetailsAsync(orderId, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(PaymentRequestDto request, CancellationToken cancellationToken)
    {
        var result = await paymentService.ProcessPaymentAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Index), new { orderId = request.OrderId });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index), new { orderId = request.OrderId });
    }
}
