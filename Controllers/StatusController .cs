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
    public class StatusController :ControllerBase
    {
     private static List<Status> Status = new List<Status>()
        {
         new Status
            {
                Statuss = "API Online"
            }
               
        };
     [HttpGet("VerStatus")]

        public ActionResult<IEnumerable<Cidade>> GetTodosOsStatus()
        {
            return Ok(Status);
        }
    }
}