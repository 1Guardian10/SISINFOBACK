using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IDetallePedido
    {
        Task CrearDetalle(DetallePedido detallePedido);

        Task<DetallePedido?> ObtenerDetallePorId(Guid id);

        Task<IEnumerable<DetallePedido>> ObtenerTodosLosDetallesPedido();
    }
}
