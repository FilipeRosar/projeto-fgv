using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Models
{
    public class ItensPedido
    {
        public int CodPedido { get; set; }
        public int CodProduto { get; set; }

        public int Quantidade { get; set; }

        public decimal PrecoUnitario { get; set; }

        public Pedido Pedido { get; set; } = null!;

        public Produto Produto { get; set; } = null!;
    }
}
