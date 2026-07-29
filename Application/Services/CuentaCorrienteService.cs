using SistemaStock.Domain.Entities;
using SistemaStock.Domain.Interfaces;

namespace SistemaStock.Api.Services
{
    public class CuentaCorrienteService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IPagoRepository _pagoRepository;

        public CuentaCorrienteService(IVentaRepository ventaRepository, IPagoRepository pagoRepository)
        {
            _ventaRepository = ventaRepository;
            _pagoRepository = pagoRepository;
        }

        public decimal CalcularDeudaCliente(int clienteId)
        {
            var ventasDelCliente = _ventaRepository.ObtenerPorEstado(EstadoVenta.Confirmada)
                                                   .Where(v => v.ClienteId == clienteId);

            decimal totalComprado = ventasDelCliente.Sum(v => v.Total);

            var pagosDelCliente = _pagoRepository.ObtenerPagosPorCliente(clienteId);
            decimal totalPagado = pagosDelCliente.Sum(p => p.Monto);

            return totalComprado - totalPagado;
        }

        public void RegistrarPago(decimal monto, string metodoPago, int? clienteId = null)
        {
            var nuevoPago = new Pago
            {
                ClienteId = clienteId,
                Monto = monto,
                Metodo = metodoPago,
                Fecha = DateTime.Now
            };

            _pagoRepository.Registrar(nuevoPago);
        }

        public IEnumerable<Pago> ObtenerIngresosDeHoy()
        {
            return _pagoRepository.ObtenerIngresosDelDia(DateTime.Today);
        }

        public IEnumerable<Pago> ObtenerIngresosPorFecha(DateTime fecha)
        {
            return _pagoRepository.ObtenerIngresosDelDia(fecha);
        }
    }
}
