using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.DTOs.Clientes
{
    public record ClienteResponse
    {
        public int CodCliente { get; set; }
        public string CNPJ { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
    }
}
