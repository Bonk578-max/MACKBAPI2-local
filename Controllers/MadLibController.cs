using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MadLibController : ControllerBase
    {
        [HttpGet("MadLib/{yourName}/{mood}/{food}/{animal}/{adjective}/{item}/{place}/{activity}")]
        public string Madlib(string yourName, string mood, string food, string animal, string adjective, string item, string place, string activity)
        {
            return $"{yourName} was feeling very {mood}. " +
                   $"They wanted some {food}, so they went out. " +
                   $"On the way, a {adjective} {animal} pushed them. " +
                   $"They grabbed a {item} and threw it at the animal. " +
                   $"Then they went to {place} to eat {food} and {activity}.";
        }
    }
}
