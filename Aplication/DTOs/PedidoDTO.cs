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
    public class PedidoDTO
    {
        public Guid id { get; set; }
        public DateTime fecha_pedido { get; set; }
        public decimal total { get; set; }
        public string? estado { get; set; }
        public Guid id_usuario { get; set; }
        public Guid id_metodo_pago { get; set; }
        public UsuarioMiniDTO? Usuario { get; set; }
        public MetodoPagoDTO? MetodoPago { get; set; }
        public List<DetalleDTO>? Detalles { get; set; }
    }
    public class CrearPedidoDTO
    {
        public decimal total { get; set; }
        public Guid id_usuario { get; set; }
        public Guid id_metodo_pago { get; set; }
    }
    public class UpdatePedidoDTO
    {
        public decimal total { get; set; }
        public string? estado { get; set; }
        public Guid id_usuario { get; set; }
        public Guid id_metodo_pago { get; set; }
    }
    public class PedidoRequestDTO
    {
        public Guid IdUsuario { get; set; }
        public Guid IdMetodoPago { get; set; }
        public List<DetalleRequestDTO>? Detalles { get; set; }
    }
    public class ProductoMiniDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public decimal? precio_unitario { get; set; }
    }

    public class DetalleResponseDTO
    {
        public Guid id { get; set; }
        public int cantidad { get; set; }
        public decimal subtotal { get; set; }
        public ProductoMiniDTO? producto { get; set; }
    }

    public class PedidoResponseDTO
    {
        public Guid id { get; set; }
        public DateTime fecha_pedido { get; set; }
        public decimal total { get; set; }
        public string? estado { get; set; }
        public UsuarioMiniDTO? usuario { get; set; }
        public MetodoPagoDTO? metodoPago { get; set; }
        public List<DetalleResponseDTO>? detalles { get; set; }
    }
}
