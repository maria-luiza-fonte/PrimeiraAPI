using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace PrimeiraAPI.Controllers
{
    [Route("api/statusAPI")]
    [ApiController]

    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "Up",
                service = "Primeira API",
                date =DateTime.Now
            });
        }
    }
}
