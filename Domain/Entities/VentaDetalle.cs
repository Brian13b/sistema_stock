using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Entities
{
    public class VentaDetalle
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public string ProductoCodigo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnidad { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnidad;
    }
}
