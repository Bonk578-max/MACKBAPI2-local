using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GreaterOrLessController : ControllerBase
    {
        [HttpGet("Compare/{num1}/{num2}")]
        public string Compare(int num1, int num2)
        {
            if (num1 == num2) return $"{num1} is equal to {num2}.";
            if (num1 > num2) return $"{num1} is greater than {num2}.";
            return $"{num1} is less than {num2}.";
        }
    }
}
