using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public string Observaciones { get; set; } = string.Empty;
    }
}
