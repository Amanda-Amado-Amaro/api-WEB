using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CidadeController : ControllerBase
    {
        private static List<Cidade> Cidade = new List<Cidade>()
        {
         new Cidade
            {
                 Nome= "Caxias do Sul"
            }
        };
     [HttpGet("VerCidade")]

        public ActionResult<IEnumerable<Cidade>> GetTodosAlunos()
        {
            return Ok(Cidade);
        }
    }
}