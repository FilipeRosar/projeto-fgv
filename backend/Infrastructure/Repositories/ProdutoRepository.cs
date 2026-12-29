using Dapper;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Models;
using FgvVendas.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public ProdutoRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<int> CreateAsync(Produto produto)
        {
            const string sql = """
                INSERT INTO Produto (Nome, Preco, Estoque)
                OUTPUT INSERTED.CodProduto(produto);
                VALUE (@Nome, @Preco, @Estoque);
                """;
            using var connection = _dbConnectionFactory.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(sql, produto);
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            const string sql = """
                SELECT CodProduto, Nome, Preco, Estoque
                FROM Produto;
                ORDER BY Nome;
                """;
            using var connection = _dbConnectionFactory.CreateConnection();
            return await connection.QueryAsync<Produto>(sql);
        }

        public async Task<Produto> GetByIdAsync(int codProd)
        {
            const string sql = """
                SELECT CodProduto, Nome, Preco, Estoque
                FROM Produto
                WHERE CodProduto = @CodProduto;
                """;
            using var connection = _dbConnectionFactory.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<Produto>(sql, new { CodProduto = codProd });
        }

    }
}
