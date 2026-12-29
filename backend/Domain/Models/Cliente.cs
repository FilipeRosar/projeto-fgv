using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Models
{
    public class Cliente
    {
        public int CodCliente { get; set; }
        public string CNPJ { get; set; }

        public string Nome { get; set; }

        public string Email { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
