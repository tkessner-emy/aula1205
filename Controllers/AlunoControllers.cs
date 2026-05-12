using System.Collections.Generic;
using System.Linq;
using aula1105.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula1105.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>();

        [HttpGet]
        public ActionResult<IEnumerable<Aluno>> Listar() => Ok(alunos);

        [HttpGet("{id}")]
        public ActionResult<Aluno> Buscar(int id)
        {
            var a = alunos.FirstOrDefault(x => x.Id == id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpPost]
        public ActionResult Cadastrar(Aluno a)
        {
            alunos.Add(a);
            return CreatedAtAction(nameof(Buscar), new { id = a.Id }, a);
        }

        [HttpPut("{id}/nome")]
        public ActionResult AlterarNome(int id, string nome)
        {
            var a = alunos.FirstOrDefault(x => x.Id == id);
            if (a == null) return NotFound();
            a.Nome = nome;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var a = alunos.FirstOrDefault(x => x.Id == id);
            if (a == null) return NotFound();
            alunos.Remove(a);
            return NoContent();
        }
    }
}