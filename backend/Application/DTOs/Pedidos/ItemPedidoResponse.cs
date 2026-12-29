using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record ItemPedidoResponse
    {
        public int CodProduto { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        public decimal Subtotal => Quantidade * PrecoUnitario;
    }
}
