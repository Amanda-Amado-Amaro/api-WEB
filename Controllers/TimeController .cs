using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _05._05.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TimeController : ControllerBase
    {
        private static List<Times> Times = new List<Times>()
        {
         new Times
            {
                Time = "Grêmio",
            },
                     new Times
            {
                Time = "Internacional",
            },
                     new Times
            {
                Time = "Juventude",
            }
        };
     [HttpGet("VerUsuario")]

        public ActionResult<IEnumerable<Cidade>> GetTodosAlunos()
        {
            return Ok(Times);
        }
    }
}