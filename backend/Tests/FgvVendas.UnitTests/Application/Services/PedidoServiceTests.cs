using FgvVendas.Application.DTOs.Pedidos;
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
    public class PedidoServiceTests
    {
        private readonly Mock<IPedidoRepository> _pedidoMock;
        private readonly Mock<IProdutoRepository> _produtoMock;
        private readonly Mock<IClienteRepository> _clienteMock;

        private readonly PedidoService _service;

        public PedidoServiceTests()
        {
            _pedidoMock = new Mock<IPedidoRepository>();
            _produtoMock = new Mock<IProdutoRepository>();
            _clienteMock = new Mock<IClienteRepository>();

            _service = new PedidoService(
                _pedidoMock.Object,
                _produtoMock.Object,
                _clienteMock.Object);
        }
        private void ConfigurarCliente()
        {
            _clienteMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Cliente { CodCliente = 1 });
        }

        private void ConfigurarProduto(int codigo, int estoque)
        {
            _produtoMock
                .Setup(r => r.GetByIdAsync(codigo))
                .ReturnsAsync(new Produto
                {
                    CodProduto = codigo,
                    Estoque = estoque
                });
        }

        private static CreatePedidoRequest CriarRequest(
            int quantidade = 2,
            decimal preco = 100m)
        {
            return new CreatePedidoRequest
            {
                CodCliente = 1,
                Itens =
                [
                    new CreateItemPedidoRequest
                {
                    CodProduto = 1,
                    Quantidade = quantidade,
                    PrecoUnitario = preco
                }
                ]
            };
        }

        private void VerificarQuePedidoNaoFoiSalvo()
        {
            _pedidoMock.Verify(
                r => r.CreateAsync(It.IsAny<Pedido>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateAsync_DeveCriarPedidoECalcularTotal()
        {
            ConfigurarCliente();
            ConfigurarProduto(1, 2);
            ConfigurarProduto(2, 3);

            var request = CriarRequest();

            request.Itens.Add(new CreateItemPedidoRequest
            {
                CodProduto = 2,
                Quantidade = 3,
                PrecoUnitario = 25.50m
            });

            _pedidoMock
                .Setup(r => r.CreateAsync(It.IsAny<Pedido>()))
                .ReturnsAsync(1);

            var resultado = await _service.CreateAsync(request);

        
            Assert.Equal(1, resultado.CodPedido);
            Assert.Equal(1, resultado.CodCliente);
            Assert.Equal(276.50m, resultado.ValorTotal);

            _pedidoMock.Verify(
                r => r.CreateAsync(It.Is<Pedido>(p =>
                    p.CodCliente == 1 &&
                    p.ValorTotal == 276.50m &&
                    p.Items.Count == 2)),
                Times.Once);
        }
        [Fact]
        public async Task CreateAsync_DeveRejeitarPedidoSemItens()
        {
            var request = new CreatePedidoRequest
            {
                CodCliente = 1,
                Itens = []
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Fact]
        public async Task CreateAsync_DeveRejeitarClienteInexistente()
        {
            _clienteMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync((Cliente?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.CreateAsync(CriarRequest()));

            VerificarQuePedidoNaoFoiSalvo();
        }

        [Fact]
        public async Task CreateAsync_DeveRejeitarProdutoInexistente()
        {
            ConfigurarCliente();

            _produtoMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync((Produto?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.CreateAsync(CriarRequest()));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public async Task CreateAsync_DeveRejeitarEstoqueInsuficiente(int estoque)
        {
            ConfigurarCliente();
            ConfigurarProduto(1, estoque);

            var request = CriarRequest(quantidade: 2);

            await Assert.ThrowsAsync<ConflitException>(
                () => _service.CreateAsync(request));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task CreateAsync_DeveRejeitarQuantidadeInvalida(int quantidade)
        {
            ConfigurarCliente();

            var request = CriarRequest(quantidade: quantidade);

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Theory]
        [InlineData("0")]
        [InlineData("-1")]
        [InlineData("10.123")]
        [InlineData("1000000")]
        public async Task CreateAsync_DeveRejeitarPrecoInvalido(string preco)
        {
            ConfigurarCliente();

            var request = CriarRequest(
                preco: decimal.Parse(
                    preco, CultureInfo.InvariantCulture));

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Fact]
        public async Task CreateAsync_DeveRejeitarProdutoDuplicado()
        {
            ConfigurarCliente();
            ConfigurarProduto(1, 10);

            var request = CriarRequest();

            request.Itens.Add(new CreateItemPedidoRequest
            {
                CodProduto = 1,
                Quantidade = 1,
                PrecoUnitario = 100m
            });

            await Assert.ThrowsAsync<DomainException>(
                () => _service.CreateAsync(request));

            VerificarQuePedidoNaoFoiSalvo();
        }
        [Fact]
        public async Task GetByIdAsync_DeveRetornarPedido()
        {
            var pedido = new PedidoDetalheResponse
            {
                CodPedido = 1,
                CodCliente = 1,
                ValorTotal = 250m
            };

            _pedidoMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(pedido);

            var resultado = await _service.GetByIdAsync(1);

            Assert.Equal(1, resultado.CodPedido);
            Assert.Equal(250m, resultado.ValorTotal);
        }
        [Fact]
        public async Task GetByIdAsync_DeveRejeitarPedidoInexistente()
        {
            _pedidoMock
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((PedidoDetalheResponse?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.GetByIdAsync(999));
        }
        [Fact]
        public async Task GetAllAsync_DeveListarPedidosSemFiltros()
        {
            var pedidos = new List<PedidoResumoResponse>
            {
                new() { CodPedido = 1 }, 
                new() { CodPedido = 2 }
            };

            _pedidoMock
                .Setup(r => r.GetAllAsync(null, null, null))
                .ReturnsAsync(pedidos);

            var resultado = await _service.GetAllAsync(null, null, null);

            Assert.Equal(2, resultado.Count());

            _pedidoMock.Verify(
                r => r.GetAllAsync(null, null, null),
                Times.Once);
        }
        [Fact]
        public async Task GetAllAsync_DeveAplicarFiltros()
        {
            var inicio = new DateOnly(2026, 12, 1);
            var fim = new DateOnly(2026, 12, 31);

            var inicioEsperado = new DateTime(2026, 12, 1);
            var fimEsperado = new DateTime(2027, 1, 1);

            var pedidos = new List<PedidoResumoResponse>
            {
                new() { CodPedido = 1, CodCliente = 1 }
            };

            _pedidoMock
                .Setup(r => r.GetAllAsync(
                    1, inicioEsperado, fimEsperado))
                .ReturnsAsync(pedidos);

            var resultado = await _service.GetAllAsync(1, inicio, fim);

            Assert.Single(resultado);

            _pedidoMock.Verify(
                r => r.GetAllAsync(
                    1, inicioEsperado, fimEsperado),
                Times.Once);
        }
        [Fact]
        public async Task GetAllAsync_DeveRejeitarPeriodoInvalido()
        {
            var inicio = new DateOnly(2026, 12, 31);
            var fim = new DateOnly(2026, 12, 1);

            await Assert.ThrowsAsync<DomainException>(
                () => _service.GetAllAsync(null, inicio, fim));

            _pedidoMock.VerifyNoOtherCalls();
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetAllAsync_DeveRejeitarCodigoClienteInvalido(int codCliente)
        {
            await Assert.ThrowsAsync<DomainException>(
                () => _service.GetAllAsync(codCliente, null, null));

            _pedidoMock.VerifyNoOtherCalls();
        }

    }
}
