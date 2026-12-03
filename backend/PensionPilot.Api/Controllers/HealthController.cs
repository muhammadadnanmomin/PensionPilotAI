
using Microsoft.AspNetCore.Mvc;

namespace PensionPilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var response = new
        {
            Status = "Healthy",
            Application = "PensionPilot AI",
            Version = "1.0.0"
        };

        return Ok(response);
    }
}
