using Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class RolDTO
    {
        public string? nombre { get; set; }
    }
    public class ListarRolDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
    }
    //clase para mapear los usuarios de cada rol
    public class RolDetalleDTO : RolDTO
    {
        public List<UsuarioDTO>? Usuarios { get; set; }
    }
}
