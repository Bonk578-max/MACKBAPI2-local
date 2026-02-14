using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OddOrEvenController : ControllerBase
    {
        [HttpGet("OddOrEven/{num}")]
        public string OddOrEven(int num)
        {
            if (num % 2 == 0)
                return $"{num} is even.";
            else
                return $"{num} is odd.";
        }
    }
}
