using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FgvVendas.Application.DTOs.Clientes
{
    public record CreateClienteRequest
    {
        [Required(ErrorMessage = "CNPJ é obrigatório.")]
        public string CNPJ { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(150, ErrorMessage = "Nome deve ter no máximo 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        [MaxLength(150, ErrorMessage = "Email deve ter no máximo 150 caracteres.")]
        public string Email { get; set; } = string.Empty;
    }
}
