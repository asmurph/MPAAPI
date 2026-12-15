using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MPAAPI.Services;

namespace MPAAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IJwtTokenService jwtTokenService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public IActionResult CreateToken(CreateTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return BadRequest("Username is required.");
        }

        var (token, expiresAt) = jwtTokenService.Create(request.Username);

        return Ok(new
        {
            Token = token,
            ExpiresAt = expiresAt
        });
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

    public sealed record CreateTokenRequest(string Username);
}
