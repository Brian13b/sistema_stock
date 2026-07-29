using SistemaStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Interfaces
{
    public interface IVentaRepository
    {
        int Crear(Venta venta); 
        void AgregarDetalles(IEnumerable<VentaDetalle> detalles);
        Venta ObtenerPorId(int id);
        IEnumerable<Venta> ObtenerPorEstado(EstadoVenta estado);
        IEnumerable<Venta> ObtenerTodas();
        void ActualizarEstado(int ventaId, EstadoVenta nuevoEstado, decimal nuevoTotal);
        void EliminarDetalle(int detalleId);
        void EliminarVentaCompleta(int ventaId);
        void ActualizarCantidadDetalle(int detalleId, int nuevaCantidad);
    }
}
