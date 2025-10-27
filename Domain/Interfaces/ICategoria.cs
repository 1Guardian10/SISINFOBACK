using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICategoria
    {
        Task CrearCategoria(Categoria categoria);

        Task<Categoria?> ObtenerCategoriaPorId(Guid id);

        Task<IEnumerable<Categoria>> ObtenerTodosLasCategorias();
    }
}
