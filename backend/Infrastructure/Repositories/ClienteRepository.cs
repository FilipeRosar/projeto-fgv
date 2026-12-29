using Dapper;
using FgvVendas.Application.Interfaces;
using FgvVendas.Domain.Exceptions;
using FgvVendas.Domain.Models;
using FgvVendas.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient;
using FgvVendas.Domain.Exceptions;

namespace FgvVendas.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ClienteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> CreateAsync(Cliente cliente)
        {
            const string sql = """
                INSERT INTO Cliente (CNPJ, Nome, Email, DataCadastro)
                OUTPUT INSERTED.CodCliente
                VALUES (@CNPJ, @Nome, @Email, @DataCadastro);
                """;
            using var connection = _connectionFactory.CreateConnection();

            try
            {
                return await connection.ExecuteScalarAsync<int>(sql, cliente);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new ConflitException("CNPJ já cadastrado.");
            }

        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            const string sql = "SELECT CodCliente, CNPJ, Nome, Email, DataCadastro FROM Cliente";
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Cliente>(sql);
        }

        public async Task<Cliente?> GetByCNPJAsync(string cnpj)
        {
            const string sql = """
                SELECT CodCliente, CNPJ, Nome, Email, DataCadastro FROM Cliente
                WHERE CNPJ = @CNPJ;
                """;

            using var connection = _connectionFactory.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<Cliente>(sql, new { CNPJ = cnpj });
        }

        public async Task<Cliente?> GetByIdAsync(int codCliente)
        {
            const string sql = """
                SELECT CodCliente, CNPJ, Nome, Email, DataCadastro FROM Cliente
                WHERE CodCliente = @CodCliente;
                """;

            using var connection = _connectionFactory.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<Cliente>(sql, new { CodCliente = codCliente });
        }
    }
}
