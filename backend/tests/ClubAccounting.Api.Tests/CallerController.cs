using Microsoft.AspNetCore.Mvc;

namespace ClubAccounting.Api.Tests;

public sealed class CallerController : ControllerBase
{
    [HttpGet("/test/caller")]
    public IActionResult Get() => Ok(new { id = User.FindFirst("sub")?.Value, name = User.Identity?.Name });
}
