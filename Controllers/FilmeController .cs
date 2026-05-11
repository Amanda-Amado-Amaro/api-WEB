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
    public class FilmeController : ControllerBase 
    {
        private static List<Filmes> Filmes = new List<Filmes>()
        {
         new Filmes
            {
                Filme = "Vingadores",
            },
                     new Filmes
            {
                Filme = "Matrix",
            },
                     new Filmes
            {
                Filme = "Interestelar",
            }
        };
     [HttpGet("VerFilme")]

        public ActionResult<IEnumerable<Cidade>> GetTodosOsFilmes()
        {
            return Ok(Filmes);
        }
    }
}