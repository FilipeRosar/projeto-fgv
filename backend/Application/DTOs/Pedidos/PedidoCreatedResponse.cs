using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record PedidoCreatedResponse
    {
        public int CodPedido { get; set; }
        public int CodCliente { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
