using FgvVendas.Application.DTOs.Pedidos;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IClienteRepository _clienteRepository;

        public PedidoService(IPedidoRepository pedidoRepository, IProdutoRepository produtoRepository, IClienteRepository clienteRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<PedidoCreatedResponse> CreateAsync(CreatePedidoRequest request)
        {
            if (request.Itens == null || request.Itens.Count == 0)
            {
                throw new DomainException("O pedido deve conter pelo menos um item.");
            }

            var cliente = await _clienteRepository.GetByIdAsync(request.CodCliente)
                ?? throw new NotFoundException($"Cliente com código {request.CodCliente} não encontrado.");

            var pedido = new Pedido
            {
                CodCliente = request.CodCliente,
                DataPedido = DateTime.UtcNow,
            };
            var produtosAdicionados = new HashSet<int>();

            foreach (var item in request.Itens)
            {
                if (item == null)
                    throw new DomainException("Item invalido");
                if (item.Quantidade <= 0)
                    throw new DomainException("A quantidade do item deve ser positiva.");
                if (item.PrecoUnitario <= 0 || decimal.Round(item.PrecoUnitario, 2) != item.PrecoUnitario || item.PrecoUnitario > 999999.99m)
                    throw new DomainException("O preço unitário do item deve ser positivo e ter no máximo duas casas decimais.");
                if(!produtosAdicionados.Add(item.CodProduto))
                    throw new DomainException($"O produto {item.CodProduto} está duplicado no pedido.");

                var produto = await _produtoRepository.GetByIdAsync(item.CodProduto)
                    ?? throw new NotFoundException($"Produto com código {item.CodProduto} não encontrado.");

                if (produto.Estoque < item.Quantidade)
                    throw new ConflitException($"Estoque insuficiente para o produto {item.CodProduto}.");
                decimal subtotal = item.Quantidade * item.PrecoUnitario;

                if (subtotal > 9999999999999999.99m - pedido.ValorTotal)
                    throw new DomainException($"Subtotal do item {item.CodProduto} excede o limite permitido.");
                pedido.Items.Add(new ItensPedido
                {
                    CodProduto = item.CodProduto,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario
                });
                pedido.ValorTotal += subtotal;
            }
            int codPedido = await _pedidoRepository.CreateAsync(pedido);

            return new PedidoCreatedResponse
            {
                CodPedido = codPedido,
                CodCliente = pedido.CodCliente,
                DataPedido = pedido.DataPedido,
                ValorTotal = pedido.ValorTotal
            };
        }
        public async Task<PedidoDetalheResponse> GetByIdAsync (int codPedido)
        {
            return await _pedidoRepository.GetByIdAsync(codPedido)
                ?? throw new NotFoundException($"Pedido com código {codPedido} não encontrado.");
        }
        public async Task<IEnumerable<PedidoResumoResponse>> GetAllAsync(int? codCliente, DateOnly? dataInicio, DateOnly? dataFim)
        {
            if (codCliente is <= 0)
            {
                throw new DomainException("Codigo do cliente invalido");
            }
            if (dataInicio > dataFim)
            {
                throw new DomainException("Data de inicio maior que data final");
            }
            
            DateTime? inicio = dataInicio?.ToDateTime(TimeOnly.MinValue);
            DateTime? fimExclusive = dataFim?.AddDays(1).ToDateTime(TimeOnly.MinValue);

            return await _pedidoRepository.GetAllAsync(codCliente, inicio, fimExclusive);
        }
    }
}
