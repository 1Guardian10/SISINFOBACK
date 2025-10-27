using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Producto
    {
        [Key]
        public Guid id { get; set; }
        [StringLength(maximumLength: 255, MinimumLength = 2)]
        public string? nombre { get; set; }
        [StringLength(maximumLength: 500, MinimumLength = 2)]
        public string? descripcion { get; set; }
        [Range(1, int.MaxValue)]
        public decimal? precio_unitario { get; set; }
        [Range(1, int.MaxValue)]
        public int? stock { get; set; }
        [StringLength(maximumLength: 20, MinimumLength = 2)]
        public string? estado { get; set; }
        [StringLength(maximumLength: 255, MinimumLength = 2)]
        public string? imagen_url { get; set; }
        public Guid? id_categoria { get; set; }
        [ForeignKey(nameof(id_categoria))]
        public Categoria? categoria { get; set; }
        public ICollection<DetallePedido>? detalles_pedido { get; set; }
    }
}
