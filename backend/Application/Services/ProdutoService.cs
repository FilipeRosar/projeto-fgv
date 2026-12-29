using FgvVendas.Application.DTOs.Produtos;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Services
{
    public class ProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }
        public async Task<ProdutoResponse> CreateAsync(CreateProdutoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Nome))
            {
                throw new DomainException("O nome do produto é obrigatório.");
            }
            if (request.Nome.Trim().Length > 150)
            {
                throw new DomainException("O nome do produto não pode exceder 150 caracteres.");
            }
            if (request.Preco <= 0)
            {
                throw new DomainException("O preço do produto deve ser maior que zero.");
            }
            if(decimal.Round(request.Preco, 2) != request.Preco)
            {
                throw new DomainException("O preço do produto deve ter no máximo duas casas decimais.");
            }
            if (request.Preco > 9999999999999999.99m)
            {
                throw new DomainException("Preço excede o limite permitido.");
            }
            if (request.Estoque < 0)
            {
                throw new DomainException("O estoque do produto não pode ser negativo.");
            }
            var produto = new Produto
            {
                Nome = request.Nome.Trim(),
                Preco = request.Preco,
                Estoque = request.Estoque
            };
            int codProduto = await _repository.CreateAsync(produto);

            return await GetByIdAsync(codProduto);
            

        }
        public async Task<ProdutoResponse> GetByIdAsync(int codProduto)
        {
            var produto = await _repository.GetByIdAsync(codProduto) 
                ?? throw new NotFoundException($"Produto com código {codProduto} não encontrado.");
            return ToDto(produto);
        }

        public async Task<IEnumerable<ProdutoResponse>> GetAllAsync()
        {
            var produtos = await _repository.GetAllAsync();
           
            return produtos.Select(ToDto).ToList();
        }


        private static ProdutoResponse ToDto(Produto produto)
        {
            return new ProdutoResponse
            {
                CodProduto = produto.CodProduto,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Estoque = produto.Estoque
            };
        }
    }
}
