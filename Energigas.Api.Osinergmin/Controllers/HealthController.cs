using Microsoft.AspNetCore.Mvc;

namespace Energigas.Api.Osinergmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "OK",
                version = "1.0.9",  
                message = "La API está funcionando correctamente.",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
