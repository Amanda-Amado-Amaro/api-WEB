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
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto
            {
                Id= 1,
                Nome= "Notebook",
                 Preco= 3550
            },
            new Produto
            {
                Id= 1,
                 Nome= "Mouse",
                 Preco= 150
            },
        };

        [HttpGet("ObterTododsOsProdutos")]

        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }

    }
}