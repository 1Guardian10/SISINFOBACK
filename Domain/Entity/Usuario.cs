using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Usuario
    {
        [Key]
        public Guid id { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 3)]
        public string? nombre { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 3)]
        public string? apellido_paterno { get; set; }

        [StringLength(maximumLength: 100, MinimumLength = 3)]
        public string? apellido_materno { get; set; }

        [StringLength(maximumLength: 255, MinimumLength = 10)]
        public string? correo { get; set; }
        [Range(10000000, 99999999)]
        public int? telefono { get; set; }
        [StringLength(maximumLength: 255, MinimumLength = 8)]
        public string? password { get; set; }
        [DataType(DataType.Date)]
        public DateTime? fecha_registro { get; set; }
        [StringLength(maximumLength: 20, MinimumLength = 2)]
        public string? estado { get; set; }

        public Guid? id_rol { get; set; }
        [ForeignKey(nameof(id_rol))]
        public Rol? rol { get; set; }

        [JsonIgnore]
        public ICollection<Pedido>? pedidos { get; set; }
    }
}
