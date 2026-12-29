using FgvVendas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Interfaces
{
    public interface IClienteRepository
    {
        Task<int> CreateAsync(Cliente cliente);
        Task<Cliente?> GetByIdAsync(int codCliente);
        Task<Cliente?> GetByCNPJAsync(string cnpj);
        Task<IEnumerable<Cliente>> GetAllAsync();
    }
}
