using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloWorldController : ControllerBase
    {
        // simple endpoint that always returns a greeting
        [HttpGet("HelloWorld")]
        public string HelloWorld()
        {
            return "Hello, World!";
        }
    }
}
