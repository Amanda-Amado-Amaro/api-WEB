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

    public class CarroController :ControllerBase
    {
        private static List<Carro> Carro = new List<Carro>()
        {
        new Carro
            {
                 Placa= "drtg164",
                Motorista= "Carlos",
                 Marca= "Pegout"
            },
            new Carro
            {
                Placa= "165jnf6",
                Motorista= "Nilso",
                 Marca= "toyota"
            },
        };

        [HttpGet("CarrosDisponiveis")]

        public ActionResult<IEnumerable<Carro>> GetTodosCarros()
        {
            return Ok(Carro);
        }

    }
}