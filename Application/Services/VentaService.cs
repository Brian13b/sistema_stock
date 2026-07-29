using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;

namespace SistemaStock.Api.Services
{
    public class VentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly IPagoRepository _pagoRepository;

        public VentaService(IVentaRepository ventaRepository, IProductoRepository productoRepository, IPagoRepository pagoRepository)
        {
            _ventaRepository = ventaRepository;
            _productoRepository = productoRepository;
            _pagoRepository = pagoRepository;
        }

        public int RegistrarNuevaVenta(Venta venta, List<VentaDetalle> detalles)
        {
            int ventaId = _ventaRepository.Crear(venta);

            foreach (var detalle in detalles)
            {
                detalle.VentaId = ventaId;
                _productoRepository.ActualizarStock(detalle.ProductoCodigo, -detalle.Cantidad);
            }

            _ventaRepository.AgregarDetalles(detalles);

            if (venta.Estado == EstadoVenta.Confirmada)
            {
                var pagoAutomatico = new Pago
                {
                    ClienteId = venta.ClienteId,
                    Monto = venta.Total,
                    Fecha = DateTime.Now,
                    Metodo = "Efectivo"
                };

                _pagoRepository.Registrar(pagoAutomatico);
            }

            return ventaId;
        }

        public void DevolverPrenda(int ventaId, int detalleId, string codigoProducto, int cantidadDevuelta, decimal precioUnidad)
        {
            var venta = _ventaRepository.ObtenerPorId(ventaId);
            if (venta == null) return;

            var detalle = venta.Detalles.FirstOrDefault(d => d.Id == detalleId);
            if (detalle == null) return;

            if (cantidadDevuelta >= detalle.Cantidad)
            {
                _ventaRepository.EliminarDetalle(detalleId);
            }
            else
            {
                int nuevaCantidad = detalle.Cantidad - cantidadDevuelta;
                _ventaRepository.ActualizarCantidadDetalle(detalleId, nuevaCantidad);
            }

            _productoRepository.ActualizarStock(codigoProducto, cantidadDevuelta);

            decimal descontarDelTotal = cantidadDevuelta * precioUnidad;
            decimal nuevoTotal = venta.Total - descontarDelTotal;

            _ventaRepository.ActualizarEstado(ventaId, venta.Estado, nuevoTotal);
        }

        public void ConfirmarVenta(int ventaId)
        {
            var venta = _ventaRepository.ObtenerPorId(ventaId);
            _ventaRepository.ActualizarEstado(ventaId, EstadoVenta.Confirmada, venta.Total);
        }

        public IEnumerable<Venta> ObtenerVentasPorEstado(EstadoVenta estado)
        {
            return _ventaRepository.ObtenerPorEstado(estado);
        }

        public IEnumerable<Venta> ObtenerTodasLasVentas()
        {
            return _ventaRepository.ObtenerTodas();
        }

        public Venta ObtenerVentaPorId(int ventaId)
        {
            return _ventaRepository.ObtenerPorId(ventaId);
        }

        public void CancelarVenta(int ventaId)
        {
            var venta = _ventaRepository.ObtenerPorId(ventaId);
            if (venta == null) return;

            foreach (var detalle in venta.Detalles)
            {
                _productoRepository.ActualizarStock(detalle.ProductoCodigo, detalle.Cantidad);
            }

            _ventaRepository.EliminarVentaCompleta(ventaId);
        }
    }
}
