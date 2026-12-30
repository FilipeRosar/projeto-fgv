using FgvVendas.Application.DTOs.Clientes;
using FgvVendas.Application.Interfaces;
using FgvVendas.Application.Services;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.UnitTests.Application.Services
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _repositoryMock;
        private readonly ClienteService _clienteService;

        public ClienteServiceTests()
        {
            _repositoryMock = new Mock<IClienteRepository>();
            _clienteService = new ClienteService(_repositoryMock.Object);
        }
        [Fact]
        public async Task CreateAsync_DeveCadastrarCliente()
        {
            var request = new CreateClienteRequest
            {
                CNPJ = "12.345.678/0001-95",
                Nome = "Empresa Teste",
                Email = "teste@email.com"
            };

            var cliente = new Cliente
            {
                CodCliente = 1,
                CNPJ = "12345678000195",
                Nome = request.Nome,
                Email = request.Email
            };
            _repositoryMock.Setup(r => r.GetByCNPJAsync(cliente.CNPJ))
                .ReturnsAsync((Cliente?)null);
            
            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Cliente>()))
                .ReturnsAsync(1);

            _repositoryMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(cliente);

            var resultado = await _clienteService.CreateAsync(request);

            Assert.Equal(1, resultado.CodCliente);
            Assert.Equal(cliente.CNPJ, resultado.CNPJ);
            Assert.Equal(cliente.Nome, resultado.Nome);

            _repositoryMock.Verify(
                r => r.CreateAsync(It.Is<Cliente>(
                    c => c.CNPJ == cliente.CNPJ)),
                Times.Once);
        }
        [Fact]
        public async Task CreateAsync_DeveRejeitarCnpjDuplicado()
        {
            var request = new CreateClienteRequest
            {
                CNPJ = "12345678000195",
                Nome = "Empresa Teste",
                Email = "teste@email.com"
            };

            _repositoryMock
                .Setup(r => r.GetByCNPJAsync(request.CNPJ))
                .ReturnsAsync(new Cliente
                {
                    CNPJ = request.CNPJ
                });

            await Assert.ThrowsAsync<ConflitException>(
                () => _clienteService.CreateAsync(request));

            _repositoryMock.Verify(
                r => r.CreateAsync(It.IsAny<Cliente>()),
                Times.Never);
        }
        [Fact]
        public async Task CreateAsync_DeveRejeitarCnpjInvalido()
        {
            var request = new CreateClienteRequest
            {
                CNPJ = "123"
            };

            await Assert.ThrowsAsync<DomainException>(
                () => _clienteService.CreateAsync(request));

            _repositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task GetByIdAsync_DeveRejeitarClienteInexistente()
        {
            _repositoryMock
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Cliente?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _clienteService.GetByIdAsync(999));
        }
    }
}
