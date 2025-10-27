using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IMetodoPago
    {
        Task CrearMetodoPago(MetodoPago metodoPago);

        Task<MetodoPago?> ObtenerMetodoPorId(Guid id);

        Task<IEnumerable<MetodoPago>> ObtenerTodosLosMedodosPago();
    }
}
