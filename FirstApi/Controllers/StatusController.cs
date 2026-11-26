using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetStatus() 
        {
            return Ok(new
            {
                Estado = "En Linea",
                Version = "1.0.0",
                FechaUtc = DateTime.UtcNow
            });
        }
    }
}
