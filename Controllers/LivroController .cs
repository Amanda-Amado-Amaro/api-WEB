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
    public class LivroController : ControllerBase
    {
        private static List<Livro> Livro = new List<Livro>()
        {
         new Livro
            {
                Nome = "Clean Code ",
            },
                     new Livro
            {
                Nome = " Dom Casmurro",
            },
                     new Livro
            {
                Nome = "O Hobbit",
            }
        };
     [HttpGet("VerNomeDoLivro")]

        public ActionResult<IEnumerable<Cidade>> GetTodosOsLivros()
        {
            return Ok(Livro);
        }
    }
}