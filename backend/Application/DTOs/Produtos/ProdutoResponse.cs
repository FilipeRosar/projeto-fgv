using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Produtos
{
    public record ProdutoResponse
    {
        public int CodProduto { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
}
