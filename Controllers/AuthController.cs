using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login([FromQuery] string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var target = string.IsNullOrWhiteSpace(returnUrl) ? "/swagger" : returnUrl;

            if (Url.IsLocalUrl(target))
            {
                return LocalRedirect(target);
            }

            return Redirect("/swagger");
        }

        var callbackUrl = Url.Action(nameof(Login), values: new { returnUrl }) ?? "/api/auth/login";
        return Challenge(
            new AuthenticationProperties { RedirectUri = callbackUrl },
            [NegotiateDefaults.AuthenticationScheme]);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            User = User.Identity?.Name,
            SubmitDraftEndpoint = "/api/cases/{caseId}/submit/draft",
            SubmitCompletedEndpoint = "/api/cases/{caseId}/submit/completed"
        });
    }
}
