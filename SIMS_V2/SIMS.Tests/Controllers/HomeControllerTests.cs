using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SIMS_V2.Controllers;

namespace SIMS.Tests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public void Index_ShouldRedirectAdminToDashboard()
    {
        var controller = new HomeController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.Role, "Admin"),
                        new Claim(ClaimTypes.NameIdentifier, "1")
                    ], "TestAuth"))
                }
            }
        };

        var result = controller.Index();

        result.Should().BeOfType<RedirectToActionResult>()
            .Which.ActionName.Should().Be("Dashboard");
        result.As<RedirectToActionResult>().ControllerName.Should().Be("AdminStudent");
    }
}
