using Microsoft.AspNetCore.Mvc;

namespace Shop.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeApiController : ControllerBase
    {
        // GET: api/home
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Welcome to the Shop API!" });
        }

        // GET: api/home/privacy
        [HttpGet("privacy")]
        public IActionResult Privacy()
        {
            return Ok(new { message = "This is the privacy endpoint." });
        }
    }
}