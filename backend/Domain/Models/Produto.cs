using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Models
{
    public class Produto
    {
        public int CodProduto { get; set; }
        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public int Estoque { get; set; }

        public ICollection<ItensPedido> ItensPedidos { get; set; } = new List<ItensPedido>();
    }
}
