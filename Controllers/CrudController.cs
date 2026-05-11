using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _05._05.Models;
using Microsoft.AspNetCore.Mvc;

namespace _05._05.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class CrudController : ControllerBase
    {
        private static List<Lista> listas = new List<Lista>();
    }

        //GET
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(listas);
        }

        // POST 
        [HttpPost]
        public IActionResult Post(Lista Lista)
        {
            listas.Add(Lista);
            return Created("", Lista);
        }


        // PUT 
        [HttpPut("{nome}")]
        public IActionResult Put(string nome, Lista listaAtualizada)
        {
            var item = listas.FirstOrDefault(x => x.Nome == nome);

            if (item == null)
                return NotFound();

            item.Nome = listaAtualizada.Nome;
            item.Idade = listaAtualizada.Idade;
            item.Nota = listaAtualizada.Nota;

            return NoContent();
        }

        // DELETE 
        [HttpDelete("{nome}")]
        public IActionResult Delete(string nome)
        {
            var item = listas.FirstOrDefault(x => x.Nome == nome);

            if (item == null)
                return NotFound();

            listas.Remove(item);

            return NoContent();
        }

    }
}