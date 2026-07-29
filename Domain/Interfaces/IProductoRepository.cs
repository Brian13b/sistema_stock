using SistemaStock.Domain.Entities;

namespace SistemaStock.Domain.Interfaces
{
    public interface IProductoRepository
    {
        IEnumerable<Producto> ObtenerTodos();
        Producto ObtenerPorCodigo(string codigo);
        void Agregar(Producto producto);
        void ActualizarStock(string codigo, int cantidadVariacion);
        void Actualizar(Producto producto);
        void Eliminar(string codigo);
    }
}