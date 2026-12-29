using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record PedidoDetalheResponse : PedidoResumoResponse
    {
        public string Email { get; set; } = string.Empty;
        public List<ItemPedidoResponse> Itens { get; set; } = [];
    }
}
