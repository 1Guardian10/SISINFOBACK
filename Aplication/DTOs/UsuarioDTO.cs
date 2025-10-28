using Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class UsuarioDTO
    {
        public string? nombre { get; set; }
        public string? apellido_paterno { get; set; }
        public string? apellido_materno { get; set; }
        public string? correo { get; set; }
        public int? telefono { get; set; }
        public string? password { get; set; }
        public Guid? id_rol { get; set; }

    }
    public class UpdateUsuarioDTO: UsuarioDTO
    {
        public DateTime? fecha_registro { get; set; }
        public string? estado { get; set; }

    }
    public class ListarUsuarioDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public string? apellido_paterno { get; set; }
        public string? apellido_materno { get; set; }
        public string? correo { get; set; }
        public int? telefono { get; set; }
        public DateTime? fecha_registro { get; set; }
        public string? estado { get; set; }
        public ListarRolDTO? Rol { get; set; }
    }
    public class UsuarioConPedidosDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public string? email { get; set; }

        public RolDTO? Rol { get; set; }
        public List<PedidoDTO>? Pedidos { get; set; }
    }
    public class UsuarioMiniDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public RolDTO? Rol { get; set; }
    }
    public class UsuarioLoginDTO
    {
        public string? correo { get; set; }
        public string? password { get; set; }
    }
}
