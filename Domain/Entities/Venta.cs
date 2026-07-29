using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Entities
{
    public enum EstadoVenta
    {
        Pendiente,
        Confirmada,
        Cancelada
    }

    public class Venta
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; } // Null = venta anónima
        public EstadoVenta Estado { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // Relación lógica con los productos que se llevaron
        public List<VentaDetalle> Detalles { get; set; } = new List<VentaDetalle>();
    }
}
