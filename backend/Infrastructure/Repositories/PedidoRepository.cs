using Dapper;
using FgvVendas.Application.DTOs.Pedidos;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using FgvVendas.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public PedidoRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<int> CreateAsync(Pedido pedido)
        {
            using var connection = _dbConnectionFactory.CreateConnection();

            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string insertPedido = """
                    INSERT INTO Pedido (CodCliente, DataPedido, ValorTotal)
                    OUTPUT INSERTED.CodPedido
                    VALUES (@CodCliente, @DataPedido, @ValorTotal);
                    """;
                int codPedido = await connection.ExecuteScalarAsync<int>(
                    insertPedido, new
                    {
                        pedido.CodCliente,
                        pedido.DataPedido,
                        pedido.ValorTotal

                    }, transaction);

                foreach (var item in pedido.Items.OrderBy(i => i.CodProduto))
                {
                    const string updateEstoque = """
                        UPDATE Produto
                        SET Estoque = Estoque - @Quantidade
                        WHERE CodProduto = @CodProduto
                        AND Estoque >= @Quantidade;
                        """;
                    int affectedRows = await connection.ExecuteAsync(
                        updateEstoque, new
                        {
                            item.CodProduto,
                            item.Quantidade
                        }, transaction);

                    if (affectedRows == 0)
                    {
                        throw new ConflitException($"Estoque insuficiente para o produto {item.CodProduto}.");
                    }
                    const string insertItem = """
                        INSERT INTO ItensPedido (CodPedido, CodProduto, Quantidade, PrecoUnitario)
                        VALUES (@CodPedido, @CodProduto, @Quantidade, @PrecoUnitario);
                        """;
                    await connection.ExecuteAsync(
                        insertItem, new
                        {
                            CodPedido = codPedido,
                            item.CodProduto,
                            item.Quantidade,
                            item.PrecoUnitario
                        }, transaction);
                }
                transaction.Commit();
                return codPedido;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<PedidoResumoResponse>> GetAllAsync(int? codCliente, DateTime? dataInicio, DateTime? dataFimExclusive)
        {
            const string sql = """
                SELECT 
                       p.CodPedido,
                       p.CodCliente,
                       c.Nome AS NomeCliente,
                       c.CNPJ,
                       p.DataPedido,
                       p.ValorTotal
                FROM Pedido p
                INNER JOIN Cliente c ON c.CodCliente = p.CodCliente
                WHERE (@CodCliente IS NULL OR p.CodCliente = @CodCliente)
                  AND (@DataInicio IS NULL OR p.DataPedido >= @DataInicio)
                  AND (@DataFimExclusive IS NULL OR p.DataPedido < @DataFimExclusive)
                  ORDER BY p.DataPedido DESC, p.CodPedido DESC;
                """;
            using var connection = _dbConnectionFactory.CreateConnection();

            return await connection.QueryAsync<PedidoResumoResponse>(sql, new
            {
                CodCliente = codCliente,
                DataInicio = dataInicio,
                DataFimExclusive = dataFimExclusive
            });
        }

        public async Task<PedidoDetalheResponse?> GetByIdAsync(int codPedido)
        {
            const string sql = """
                SELECT
                    p.CodPedido,
                    p.CodCliente,
                    c.Nome AS NomeCliente,
                    c.CNPJ,
                    c.Email,
                    p.DataPedido,
                    p.ValorTotal
                FROM Pedido p
                INNER JOIN Cliente c ON c.CodCliente = p.CodCliente
                WHERE p.CodPedido = @CodPedido;

                SELECT
                    i.CodProduto,
                    pr.Nome AS NomeProduto,
                    i.Quantidade,
                    i.PrecoUnitario
                FROM ItensPedido i
                INNER JOIN Produto pr ON pr.CodProduto = i.CodProduto
                WHERE i.CodPedido = @CodPedido;
            """;
            using var connection = _dbConnectionFactory.CreateConnection();

            using var result = await connection.QueryMultipleAsync(sql, new { CodPedido = codPedido });

            var pedido = await result.ReadSingleOrDefaultAsync<PedidoDetalheResponse>();

            if (pedido == null)
                return null;    

            pedido.Itens = (await result.ReadAsync<ItemPedidoResponse>()).ToList();
            return pedido;
        }
    }
}
