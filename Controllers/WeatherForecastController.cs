using Microsoft.AspNetCore.Mvc;

namespace OlaMundoApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OlaMundoController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Olá, Mundo!";
        }
    }
}
