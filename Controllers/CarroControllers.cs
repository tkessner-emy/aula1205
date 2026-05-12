using System.Collections.Generic;
using System.Linq;
using aula1105.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula1105.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>();

        [HttpGet]
        public ActionResult<IEnumerable<Carro>> Listar() => Ok(carros);

        [HttpGet("{id}")]
        public ActionResult<Carro> Buscar(int id)
        {
            var c = carros.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public ActionResult Cadastrar(Carro c)
        {
            carros.Add(c);
            return CreatedAtAction(nameof(Buscar), new { id = c.Id }, c);
        }

        [HttpPut("{id}/nome")]
        public ActionResult AlterarNome(int id, string nome)
        {
            var c = carros.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            c.Nome = nome;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var c = carros.FirstOrDefault(x => x.Id == id);
            if (c == null) return NotFound();
            carros.Remove(c);
            return NoContent();
        }
    }
}