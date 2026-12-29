using FgvVendas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Application.Interfaces
{
    public interface IProdutoRepository
    {
        Task<int> CreateAsync(Produto produto);
        Task<Produto?> GetByIdAsync(int codProd);
        Task<IEnumerable<Produto>> GetAllAsync();
    }
}
