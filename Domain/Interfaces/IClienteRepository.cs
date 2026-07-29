using SistemaStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaStock.Domain.Interfaces
{
    public interface IClienteRepository
    {
        IEnumerable<Cliente> ObtenerTodos();
        Cliente ObtenerPorId(int id);
        int Agregar(Cliente cliente);
    }
}
