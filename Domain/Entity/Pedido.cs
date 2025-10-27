using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Pedido
    {
        [Key]
        public Guid id { get; set; }
        [DataType(DataType.Date)]
        public DateTime fecha_pedido { get; set; }
        [Range(1, int.MaxValue)]
        public decimal total { get; set; }
        [StringLength(maximumLength: 20, MinimumLength = 2)]
        public string? estado { get; set; }
        public Guid id_usuario { get; set; }
        public Guid id_metodo_pago { get; set; }
        [ForeignKey(nameof(id_usuario))]
        public Usuario? usuario { get; set; }
        [ForeignKey(nameof(id_metodo_pago))]
        public MetodoPago? metodoPago { get; set; }
        public ICollection<DetallePedido>? detalles_pedido { get; set; }
    }
}
