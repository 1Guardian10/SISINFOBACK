using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IProducto
    {
        Task CrearProducto(Producto producto);

        Task<Producto?> ObtenerProductoPorId(Guid id);

        Task<IEnumerable<Producto>> ObtenerTodosLosProductos();

        Task ActualizarProducto(Producto producto);
    }
}
