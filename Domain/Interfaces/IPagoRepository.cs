using SistemaStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Interfaces
{
    public interface IPagoRepository
    {
        void Registrar(Pago pago);
        IEnumerable<Pago> ObtenerIngresosDelDia(DateTime fecha);
        IEnumerable<Pago> ObtenerPagosPorCliente(int clienteId);
        IEnumerable<Pago> ObtenerTodos();
    }
}
