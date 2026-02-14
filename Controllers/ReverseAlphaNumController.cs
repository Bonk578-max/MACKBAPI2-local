using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReverseAlphaNumController : ControllerBase
    {
        [HttpGet("ReverseAlphaNum/{LetterNum}")]
        public string ReverseAlphaNum(string LetterNum)
        {
            string rev = "";
            for (int i = LetterNum.Length - 1; i >= 0; i--)
                rev += LetterNum[i];
            return $"The reverse of {LetterNum} is {rev}.";
        }
    }
}
