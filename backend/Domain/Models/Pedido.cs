using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Models
{
    public class Pedido
    {
        public int CodPedido { get; set; }
        public int CodCliente { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.UtcNow;

        public decimal ValorTotal { get; set; }

        public Cliente cliente { get; set; } = null!;

        public ICollection<ItensPedido> Items { get; set; } = new List<ItensPedido>();
    }
}
