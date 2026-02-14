using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Magic8BallController : ControllerBase
    {
        [HttpPost("Fortune/{Question}")]
        public string Fortune(string Question)
        {
            string[] answers = {"Signs point to no","Absolutely not","Possibly?","Your luck isn't looking so well","Positively","I can't tell you now. Try again later","No doubt about it","Fortune is in your favor"};
            Random rng = new Random();
            return answers[rng.Next(answers.Length)];
        }
    }
}
