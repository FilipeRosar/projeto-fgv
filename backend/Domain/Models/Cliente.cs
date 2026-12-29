using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Models
{
    public class Cliente
    {
        public int CodCliente { get; set; }
        public string CNPJ { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
