using Dapper;
using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;
using SistemaStock.Infrastructure.Data;
using System.Collections.Generic;

namespace SistemaStock.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly SqliteConnectionFactory _connectionFactory;

        public ProductoRepository(SqliteConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Producto> ObtenerTodos()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.Query<Producto>("SELECT * FROM Productos");
        }

        public Producto ObtenerPorCodigo(string codigo)
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.QuerySingleOrDefault<Producto>(
                "SELECT * FROM Productos WHERE Codigo = @Codigo",
                new { Codigo = codigo });
        }

        public void Agregar(Producto producto)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO Productos (Codigo, Titulo, Descripcion, Talle, Color, Precio, Cantidad, PrecioCosto) 
                VALUES (@Codigo, @Titulo, @Descripcion, @Talle, @Color, @Precio, @Cantidad, @PrecioCosto)";

            connection.Execute(sql, producto);
        }

        public void ActualizarStock(string codigo, int cantidadVariacion)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                UPDATE Productos 
                SET Cantidad = Cantidad + @Variacion 
                WHERE Codigo = @Codigo";

            connection.Execute(sql, new { Variacion = cantidadVariacion, Codigo = codigo });
        }

        public void Actualizar(Producto producto)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                UPDATE Productos 
                SET Titulo = @Titulo, 
                    Descripcion = @Descripcion, 
                    Talle = @Talle, 
                    Color = @Color, 
                    Precio = @Precio, 
                    Cantidad = @Cantidad, 
                    PrecioCosto = @PrecioCosto
                WHERE Codigo = @Codigo";

            connection.Execute(sql, producto);
        }

        public void Eliminar(string codigo)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Execute("DELETE FROM Productos WHERE Codigo = @Codigo", new { Codigo = codigo });
        }
    }
}