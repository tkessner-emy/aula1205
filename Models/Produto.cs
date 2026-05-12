using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula1105
{
    public class Produto
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public decimal Preco { get; set; }
    }
}
