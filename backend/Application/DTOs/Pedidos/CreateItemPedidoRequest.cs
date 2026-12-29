using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record CreateItemPedidoRequest
    {
        public int CodProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
