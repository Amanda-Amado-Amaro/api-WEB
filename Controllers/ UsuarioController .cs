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
    public class  UsuarioController      : ControllerBase
    {
        private static List<Usuario> Usuario = new List<Usuario>()
        {
         new Usuario
            {
                Nome= "Thiago",
                Idade= 30
            }
        };
     [HttpGet("VerUsuario")]

        public ActionResult<IEnumerable<Cidade>> GetTodosAlunos()
        {
            return Ok(Usuario);
        }
    }
        
    }
