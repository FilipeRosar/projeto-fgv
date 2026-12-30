using FgvVendas.Application.DTOs.Produtos;
using FgvVendas.Application.Interfaces;
using FgvVendas.Application.Services;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FgvVendas.UnitTests.Application.Services
{
    public class ProdutoServiceTests
    {
        private readonly Mock<IProdutoRepository> _repositoryMock;
        private readonly ProdutoService _service;

        public ProdutoServiceTests()
        {
            _repositoryMock = new Mock<IProdutoRepository>();
            _service = new ProdutoService(_repositoryMock.Object);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        public async Task CreateAsync_DeveCadastrarProduto(int estoque)
        {
            var request = new CreateProdutoRequest
            {
                Nome = "  Monitor LED  ",
                Preco = 899.90m,
                Estoque = estoque
            };

            var produto = new Produto
            {
                CodProduto = 1,
                Nome = "Monitor LED",
                Preco = 899.90m,
                Estoque = estoque
            };

            _repositoryMock
                .Setup(r => r.CreateAsync(It.IsAny<Produto>()))
                .ReturnsAsync(1);

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(produto);

            var resultado = await _service.CreateAsync(request);

            Assert.Equal(1, resultado.CodProduto);
            Assert.Equal(produto.Nome, resultado.Nome);
            Assert.Equal(produto.Preco, resultado.Preco);
            Assert.Equal(estoque, resultado.Estoque);

            _repositoryMock.Verify(
                r => r.CreateAsync(It.Is<Produto>(p =>
                    p.Nome == produto.Nome &&
                    p.Preco == produto.Preco &&
                    p.Estoque == estoque)),
                Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateAsync_DeveRejeitarNomeInvalido(
            string nome)
        {
            var request = new CreateProdutoRequest
            {
                Nome = nome,
                Preco = 100m,
                Estoque = 5
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            _repositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CreateAsync_DeveRejeitarNomeMuitoLongo()
        {
            var request = new CreateProdutoRequest
            {
                Nome = new string('A', 151),
                Preco = 100m,
                Estoque = 5
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            _repositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-1")]
        [InlineData("10.123")]
        [InlineData("10000000000000000")]
        public async Task CreateAsync_DeveRejeitarPrecoInvalido(
            string preco)
        {
            var request = new CreateProdutoRequest
            {
                Nome = "Monitor",
                Preco = decimal.Parse(
                    preco, CultureInfo.InvariantCulture),
                Estoque = 5
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            _repositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task CreateAsync_DeveRejeitarEstoqueNegativo()
        {
            var request = new CreateProdutoRequest
            {
                Nome = "Monitor",
                Preco = 100m,
                Estoque = -1
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            _repositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task GetByIdAsync_DeveRejeitarProdutoInexistente()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Produto?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.GetByIdAsync(999));
        }
    }
}

