using Dapper;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using SistemaStock.Infrastructure.Data;
using System.Collections.Generic;

namespace SistemaStock.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public ClienteRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Cliente> ObtenerTodos()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Cliente>("SELECT * FROM Clientes ORDER BY Nombre");
        }

        public Cliente ObtenerPorId(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.QuerySingleOrDefault<Cliente>(
                "SELECT * FROM Clientes WHERE Id = @Id", new { Id = id });
        }

        public int Agregar(Cliente cliente)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO Clientes (Nombre, Telefono, Observaciones) 
                VALUES (@Nombre, @Telefono, @Observaciones);
                SELECT last_insert_rowid();";

            return connection.ExecuteScalar<int>(sql, cliente);
        }
    }
}