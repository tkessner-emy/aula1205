using System.Collections.Generic;
using System.Linq;
using aula1105.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula1105.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>();

        [HttpGet]
        public ActionResult<IEnumerable<Livro>> Listar() => Ok(livros);

        [HttpGet("{id}")]
        public ActionResult<Livro> Buscar(int id)
        {
            var l = livros.FirstOrDefault(x => x.Id == id);
            if (l == null) return NotFound();
            return Ok(l);
        }

        [HttpPost]
        public ActionResult Cadastrar(Livro l)
        {
            livros.Add(l);
            return CreatedAtAction(nameof(Buscar), new { id = l.Id }, l);
        }

        [HttpPut("{id}/nome")]
        public ActionResult AlterarNome(int id, string nome)
        {
            var l = livros.FirstOrDefault(x => x.Id == id);
            if (l == null) return NotFound();
            l.Nome = nome;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var l = livros.FirstOrDefault(x => x.Id == id);
            if (l == null) return NotFound();
            livros.Remove(l);
            return NoContent();
        }
    }
}