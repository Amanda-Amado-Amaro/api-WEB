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
    public class  MensagemController  : ControllerBase
    {
        private static List<Mensagem> Mensagem = new List<Mensagem>()
        {
         new Mensagem
            {
                 Fala= " Bem-vindo à API .NET 8."
            }
        };
     [HttpGet("VerCidade")]

        public ActionResult<IEnumerable<Cidade>> GetTodosAlunos()
        {
            return Ok(Mensagem);
        }
    }
}