using Microsoft.AspNetCore.Mvc;

namespace RecipeManager.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Message = "RecipeManager API is running!",
            Status = "OK"
        });
    }
}