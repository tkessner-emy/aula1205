using System.Collections.Generic;
using System.Linq;
using aula1105.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula1105.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new List<Jogo>();

        [HttpGet]
        public ActionResult<IEnumerable<Jogo>> Listar() => Ok(jogos);

        [HttpGet("{id}")]
        public ActionResult<Jogo> Buscar(int id)
        {
            var j = jogos.FirstOrDefault(x => x.Id == id);
            if (j == null) return NotFound();
            return Ok(j);
        }

        [HttpPost]
        public ActionResult Cadastrar(Jogo j)
        {
            jogos.Add(j);
            return CreatedAtAction(nameof(Buscar), new { id = j.Id }, j);
        }

        [HttpPut("{id}/nome")]
        public ActionResult AlterarNome(int id, string nome)
        {
            var j = jogos.FirstOrDefault(x => x.Id == id);
            if (j == null) return NotFound();
            j.Nome = nome;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var j = jogos.FirstOrDefault(x => x.Id == id);
            if (j == null) return NotFound();
            jogos.Remove(j);
            return NoContent();
        }
    }
}