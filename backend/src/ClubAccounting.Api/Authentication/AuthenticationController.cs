using ClubAccounting.Application.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubAccounting.Api.Authentication;

[ApiController]
[Route("api/auth")]
public sealed class AuthenticationController(LoginHandler handler) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest();
        }

        var result = await handler.HandleAsync(new LoginInput(request.Username, request.Password), cancellationToken);
        if (result is null)
        {
            return new JsonResult(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Invalid username or password."
            })
            {
                StatusCode = StatusCodes.Status403Forbidden,
                ContentType = "application/problem+json"
            };
        }

        return Ok(new LoginResponse(result.AccessToken, result.RefreshToken, result.ExpiresIn));
    }
}
