using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class DetallePedido
    {
        [Key]
        public Guid id { get; set; }
        [Range(1, int.MaxValue)]
        public int cantidad { get; set; }
        [Range(1, int.MaxValue)]
        public decimal subtotal { get; set; }
        public Guid id_pedido { get; set; }
        public Guid id_producto { get; set; }
        [ForeignKey(nameof(id_producto))]
        public Producto? producto { get; set; }
        [ForeignKey(nameof(id_pedido))]
        public Pedido? pedido { get; set; }
    }
}
