
using aula1105;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private static List<Produto> produtos = new List<Produto>();

    [HttpGet]
    public ActionResult<IEnumerable<Produto>> Listar()
    {
        return Ok(produtos);
    }

    [HttpGet("{id}")]
    public ActionResult<Produto> BuscarPorId(int id)
    {
        var p = produtos.FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();
        return Ok(p);
    }

    [HttpPost]
    public ActionResult Cadastrar(Produto p)
    {
        produtos.Add(p);
        return CreatedAtAction(nameof(BuscarPorId), new { id = p.Id }, p);
    }

    [HttpPut("{id}/nome")]
    public ActionResult AlterarNome(int id, string nome)
    {
        var p = produtos.FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();

        p.Nome = nome;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Remover(int id)
    {
        var p = produtos.FirstOrDefault(x => x.Id == id);
        if (p == null) return NotFound();

        produtos.Remove(p);
        return NoContent();
    }
}