using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace IntelSapIntegration.RnifReceiver.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class Ping : ControllerBase
    {
        // GET: api/<Ping>
        [HttpGet]
        public string Get()
        {
            return "OKAY";
        }
    }
}
