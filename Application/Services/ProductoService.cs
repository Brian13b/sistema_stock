using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;

namespace SistemaStock.Api.Services
{
    public class ProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public IEnumerable<Producto> ObtenerInventario()
        {
            return _productoRepository.ObtenerTodos();
        }

        public void AgregarNuevoProducto(Producto producto)
        {
            _productoRepository.Agregar(producto);
        }

        public void ModificarStock(string codigo, int cantidadVariacion)
        {
            _productoRepository.ActualizarStock(codigo, cantidadVariacion);
        }

        public void ModificarProducto(Producto producto)
        {
            _productoRepository.Actualizar(producto);
        }
    }
}
