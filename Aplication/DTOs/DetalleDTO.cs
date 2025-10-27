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
    public class DetalleDTO
    {
        public Guid id { get; set; }
        public int cantidad { get; set; }
        public decimal subtotal { get; set; }
        public Guid id_pedido { get; set; }
        public Guid id_producto { get; set; }
        public ProductoDTO? Producto { get; set; }
    }
    public class CrearDetalleDTO
    {
        public int cantidad { get; set; }
        public decimal subtotal { get; set; }
        public Guid id_pedido { get; set; }
        public Guid id_producto { get; set; }
    }
    public class DetalleRequestDTO
    {
        public Guid id { get; set; }
        public int cantidad { get; set; }
    }
}
