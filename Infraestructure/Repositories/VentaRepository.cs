using Dapper;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using SistemaStock.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;

namespace SistemaStock.Infrastructure.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public VentaRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int Crear(Venta venta)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO Ventas (ClienteId, Estado, Fecha, Total) 
                VALUES (@ClienteId, @Estado, @Fecha, @Total);
                SELECT last_insert_rowid();";

            return connection.ExecuteScalar<int>(sql, venta);
        }

        public void AgregarDetalles(IEnumerable<VentaDetalle> detalles)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO VentaDetalles (VentaId, ProductoCodigo, Cantidad, PrecioUnidad) 
                VALUES (@VentaId, @ProductoCodigo, @Cantidad, @PrecioUnidad)";

            connection.Execute(sql, detalles);
        }

        public Venta ObtenerPorId(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var venta = connection.QuerySingleOrDefault<Venta>(
                "SELECT * FROM Ventas WHERE Id = @Id", new { Id = id });

            if (venta != null)
            {
                var detalles = connection.Query<VentaDetalle>(
                    "SELECT * FROM VentaDetalles WHERE VentaId = @Id", new { Id = id });
                venta.Detalles = detalles.ToList();
            }

            return venta;
        }

        public IEnumerable<Venta> ObtenerPorEstado(EstadoVenta estado)
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Venta>(
                "SELECT * FROM Ventas WHERE Estado = @Estado",
                new { Estado = (int)estado });
        }

        public IEnumerable<Venta> ObtenerTodas()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Venta>("SELECT * FROM Ventas ORDER BY Fecha DESC");
        }


        public void ActualizarEstado(int ventaId, EstadoVenta nuevoEstado, decimal nuevoTotal)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                UPDATE Ventas 
                SET Estado = @Estado, Total = @Total 
                WHERE Id = @Id";

            connection.Execute(sql, new { Estado = (int)nuevoEstado, Total = nuevoTotal, Id = ventaId });
        }

        public void EliminarDetalle(int detalleId)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Execute("DELETE FROM VentaDetalles WHERE Id = @Id", new { Id = detalleId });
        }

        public void EliminarVentaCompleta(int ventaId)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Execute("DELETE FROM VentaDetalles WHERE VentaId = @Id", new { Id = ventaId });
            connection.Execute("DELETE FROM Ventas WHERE Id = @Id", new { Id = ventaId });
        }

        public void ActualizarCantidadDetalle(int detalleId, int nuevaCantidad)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Execute(
                "UPDATE VentaDetalles SET Cantidad = @NuevaCantidad WHERE Id = @Id",
                new { NuevaCantidad = nuevaCantidad, Id = detalleId });
        }
    }
}