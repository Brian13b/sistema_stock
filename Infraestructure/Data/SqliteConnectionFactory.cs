using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.IO;

namespace SistemaStock.Infrastructure.Data
{
    public class SqliteConnectionFactory
    {
        private readonly string _connectionString;

        public SqliteConnectionFactory()
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(folder, "SistemaStock");

            if (!Directory.Exists(appFolder))
                Directory.CreateDirectory(appFolder);

            string dbPath = Path.Combine(appFolder, "datos.db");
            _connectionString = $"Data Source={dbPath};";

            InicializarBaseDeDatos();
        }

        public IDbConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        private void InicializarBaseDeDatos()
        {
            using var connection = CreateConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
        CREATE TABLE IF NOT EXISTS Productos (
            Codigo TEXT PRIMARY KEY,
            Titulo TEXT NOT NULL,
            Descripcion TEXT,
            Talle TEXT,
            Color TEXT,
            Precio DECIMAL NOT NULL,
            Cantidad INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Clientes (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nombre TEXT NOT NULL,
            Telefono TEXT,
            Observaciones TEXT
        );

        CREATE TABLE IF NOT EXISTS Ventas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ClienteId INTEGER NULL,
            Estado INTEGER NOT NULL, -- Guardamos el Enum como número (0, 1, 2)
            Fecha DATETIME NOT NULL,
            Total DECIMAL NOT NULL,
            FOREIGN KEY(ClienteId) REFERENCES Clientes(Id)
        );

        CREATE TABLE IF NOT EXISTS VentaDetalles (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VentaId INTEGER NOT NULL,
            ProductoCodigo TEXT NOT NULL,
            Cantidad INTEGER NOT NULL,
            PrecioUnidad DECIMAL NOT NULL,
            FOREIGN KEY(VentaId) REFERENCES Ventas(Id),
            FOREIGN KEY(ProductoCodigo) REFERENCES Productos(Codigo)
        );

        CREATE TABLE IF NOT EXISTS Pagos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ClienteId INTEGER NULL,
            Monto DECIMAL NOT NULL,
            Metodo TEXT NOT NULL,
            Fecha DATETIME NOT NULL,
            FOREIGN KEY(ClienteId) REFERENCES Clientes(Id)
        );
    ";
            command.ExecuteNonQuery();
            try
            {
                command.CommandText = "ALTER TABLE Productos ADD COLUMN PrecioCosto DECIMAL NOT NULL DEFAULT 0;";
                command.ExecuteNonQuery();
            }
            catch
            {
            }
        }
    }
}
