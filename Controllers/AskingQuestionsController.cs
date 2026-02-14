using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AskingQuestionsController : ControllerBase
    {
        [HttpGet]
        [Route("Questions/{userName}/{userTime}")]
        public string NameTime(string userName, string userTime)
        {
            return $"Hello {userName}! You woke up at {userTime} today.";
        }
    }
}