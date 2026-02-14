using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuessItController : ControllerBase
    {
        private string Check(int guess, int max)
        {
            if (guess < 1 || guess > max)
                return $"Please guess a number between 1 and {max}";
            Random rnd = new Random();
            int num = rnd.Next(1, max + 1);
            if (guess == num) return $"The number was {num}. You got it!";
            if (guess > num) return $"Your guess was too high. The number was {num}.";
            return $"Your guess was too low. The number was {num}.";
        }

        [HttpPost("EasyMode/{Guess}")]
        public string EasyMode(int Guess) => Check(Guess, 10);
        [HttpPost("MediumMode/{Guess}")]
        public string MediumMode(int Guess) => Check(Guess, 50);
        [HttpPost("HardMode/{Guess}")]
        public string HardMode(int Guess) => Check(Guess, 100);
    }
}
