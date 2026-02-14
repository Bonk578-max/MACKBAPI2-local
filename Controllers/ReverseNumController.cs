using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReverseNumController : ControllerBase
    {
        [HttpGet("ReverseItNum/{digits}")]
        public string ReverseItNum(int digits)
        {
            string s = digits.ToString();
            string rev = "";
            for (int i = s.Length - 1; i >= 0; i--)
                rev += s[i];
            return $"The reverse of {digits} is {rev}.";
        }
    }
}
