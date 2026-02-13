using Microsoft.AspNetCore.Mvc;

namespace Moisture.Backend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            ts = DateTime.UtcNow.ToString("O")
        });
    }
}

