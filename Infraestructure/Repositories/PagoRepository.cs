using Dapper;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using SistemaStock.Infrastructure.Data;
using System;
using System.Collections.Generic;

namespace SistemaStock.Infrastructure.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public PagoRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public void Registrar(Pago pago)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO Pagos (ClienteId, Monto, Metodo, Fecha) 
                VALUES (@ClienteId, @Monto, @Metodo, @Fecha)";

            connection.Execute(sql, pago);
        }

        public IEnumerable<Pago> ObtenerIngresosDelDia(DateTime fecha)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                SELECT * FROM Pagos 
                WHERE date(Fecha) = date(@Fecha) 
                ORDER BY Fecha DESC";

            return connection.Query<Pago>(sql, new { Fecha = fecha.ToString("yyyy-MM-dd") });
        }

        public IEnumerable<Pago> ObtenerPagosPorCliente(int clienteId)
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Pago>(
                "SELECT * FROM Pagos WHERE ClienteId = @ClienteId",
                new { ClienteId = clienteId });
        }

        public IEnumerable<Pago> ObtenerTodos()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Pago>("SELECT * FROM Pagos");
        }
    }
}