using FgvVendas.Application.DTOs.Pedidos;
using FgvVendas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Interfaces
{
    public interface IPedidoRepository
    {
        Task<int> CreateAsync(Pedido pedido);

        Task<PedidoDetalheResponse?> GetByIdAsync(int codPedido);

        Task<IEnumerable<PedidoResumoResponse>> GetAllAsync(
            int? codCliente,
            DateTime? dataInicio,
            DateTime? dataFimExclusive
        );
    }
}
