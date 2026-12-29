using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FgvVendas.Application.DTOs.Produtos
{
    public record CreateProdutoRequest
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [MaxLength(150, ErrorMessage = "O nome do produto não pode exceder 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;
        [Required(ErrorMessage = "O preço do produto é obrigatório.")]
        public decimal Preco { get; set; }
        [Required(ErrorMessage = "O estoque do produto é obrigatório.")]
        public int Estoque { get; set; }
    }
}
