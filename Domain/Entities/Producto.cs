using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Entities
{
    public class Producto
    {
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Talle { get; set; }
        public string Color { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioCosto { get; set; }
    }
}
