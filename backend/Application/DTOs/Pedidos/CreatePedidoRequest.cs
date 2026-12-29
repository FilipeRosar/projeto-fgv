using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record CreatePedidoRequest
    {
        public int CodCliente { get; set; }
        public List<CreateItemPedidoRequest> Itens { get; set; } = [];
    }
}
