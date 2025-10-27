using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUsuario
    {
        Task CrearUsuario(Usuario usuario);

        Task<Usuario?> ObtenerUsuarioPorId(Guid id);

        Task<IEnumerable<Usuario>> ObtenerTodosLosUsuarios();

        Task ActualizarUsuario(Usuario usuario);
    }
}
