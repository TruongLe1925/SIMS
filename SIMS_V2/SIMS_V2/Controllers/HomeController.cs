using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SIMS_V2.Models;

namespace SIMS_V2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var isAdmin = User.Claims
                    .Any(c => c.Type == ClaimTypes.Role && string.Equals(c.Value?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase));
                var isLecturer = User.Claims
                    .Any(c => c.Type == ClaimTypes.Role && string.Equals(c.Value?.Trim(), "Lecturer", StringComparison.OrdinalIgnoreCase));

                if (isAdmin)
                {
                    return RedirectToAction("Dashboard", "AdminStudent");
                }

                if (isLecturer)
                {
                    return RedirectToAction("Manage", "Course");
                }

                return RedirectToAction("Index", "Student");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
