using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DATA
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        // Definiciones de DbSet
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<MetodoPago> Metodos_Pago { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> Detalles_Pedidos { get; set; }

        // Sobrescribimos este método para configurar el modelo de datos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Producto>()
                .Property(p => p.precio_unitario)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Pedido>()
                .Property(p => p.total)
                .HasPrecision(18, 2);
            modelBuilder.Entity<DetallePedido>()
                .Property(dp => dp.subtotal)
                .HasPrecision(18, 2);
        }
    }
}
