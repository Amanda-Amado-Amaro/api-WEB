using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _05._05.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class  AlunoController : ControllerBase
    {
        private static List<Alunos> Alunos = new List<Alunos>()
        {
        new Alunos
            {
                 Nome= "Amanda",
                Idade= 17,
                 Nota= 9
            },
            new Alunos
            {
                Nome= "Lilo",
                Idade= 17,
                 Nota= 6
            },
        };

        [HttpGet("VerTodosOsAlunos")]

        public ActionResult<IEnumerable<Alunos>> GetTodosAlunos()
        {
            return Ok(Alunos);
        }


    }
}