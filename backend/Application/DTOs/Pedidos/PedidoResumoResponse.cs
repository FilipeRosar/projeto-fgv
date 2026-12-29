using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Pedidos
{
    public record PedidoResumoResponse
    {
        public int CodPedido { get; set; }
        public int CodCliente { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        public DateTime DataPedido { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
