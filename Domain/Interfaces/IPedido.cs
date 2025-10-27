using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPedido
    {
        Task CrearPedido(Pedido pedido);

        Task<Pedido?> ObtenerPedidoPorId(Guid id);

        Task<IEnumerable<Pedido>> ObtenerTodosLosPedidos();

        Task ActualizarPedido(Pedido pedido);
    }

}

