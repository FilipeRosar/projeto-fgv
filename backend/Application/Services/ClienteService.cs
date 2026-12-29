using FgvVendas.Application.DTOs.Clientes;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using FgvVendas.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }
        public async Task<ClienteResponse> GetByIdAsync(int codCliente)
        {
            var cliente = await _clienteRepository.GetByIdAsync(codCliente)
                ?? throw new NotFoundException($"Cliente com código {codCliente} não encontrado.");
            
            return toDto(cliente);
        }
        public async Task<ClienteResponse> CreateAsync(CreateClienteRequest request)
        {
            string cnpj = CNPJValidator.Normalize(request.CNPJ);

            var existing = await _clienteRepository.GetByCNPJAsync(cnpj);

            if (existing != null)
            {
                throw new ConflitException($"Cliente com CNPJ {cnpj} já existe.");
            }
            var cliente = new Cliente
            {
                CNPJ = cnpj,
                Nome = request.Nome,
                Email = request.Email
            };
            int codCliente = await _clienteRepository.CreateAsync(cliente);

            return await GetByIdAsync(codCliente);
        }

        public async Task<ClienteResponse> GetByCNPJAsync(string cnpj)
        {
            cnpj = CNPJValidator.Normalize(cnpj);

            var cliente = await _clienteRepository.GetByCNPJAsync(cnpj)
                ?? throw new NotFoundException($"Cliente com CNPJ {cnpj} não encontrado.");
            
            return toDto(cliente);
        }
        public async Task<IEnumerable<ClienteResponse>> GetAllAsync()
        {
            var clientes = await _clienteRepository.GetAllAsync();
            return clientes.Select(toDto).ToList();
        }

        private static ClienteResponse toDto(Cliente cliente)
        {
            return new ClienteResponse
            {
                CodCliente = cliente.CodCliente,
                CNPJ = cliente.CNPJ,
                Nome = cliente.Nome,
                Email = cliente.Email,
                DataCadastro = cliente.DataCadastro
            };
        }
    }
}
