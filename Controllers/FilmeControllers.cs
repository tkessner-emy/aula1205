using System.Collections.Generic;
using System.Linq;
using aula1105.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula1105.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
        {
            new Filme {Id =1, Nome="Emily"},
            new Filme {Id=2, Nome = "Pietro"}
        };

        [HttpGet]
        public ActionResult<IEnumerable<Filme>> Listar()
        {
            return Ok(filmes);
        }

        [HttpGet("{id}")]
        public ActionResult<Filme> Buscar(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null)
                return NotFound();

            return Ok(filme);
        }

        [HttpPost]
        public ActionResult Cadastrar(Filme filme)
        {
            filmes.Add(filme);
            return CreatedAtAction(nameof(Buscar), new { id = filme.Id }, filme);
        }

        [HttpPut("{id}/nome")]
        public ActionResult AlterarNome(int id, [FromBody] Filme flm)
        {
            var filme = filmes.FirstOrDefault(f => flm.Id == id);
            if (filme == null)
                return NotFound();

            filme.Nome = flm.Nome;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null)
                return NotFound();

            filmes.Remove(filme);
            return NoContent();
        }
    }
}