using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetoTecnico.Core.Entities;

namespace RetoTecnico.Infrastructure.Data
{
    /// Contexto de la base de datos de la aplicación.
    /// Define las tablas y configuraciones de Entity Framework Core.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NumeroPedido).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.NumeroPedido).IsUnique(); // El número de pedido debe ser único
                entity.Property(e => e.Cliente).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Total).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Estado).IsRequired().HasMaxLength(50);
            });

            // Configuración de la entidad User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique(); // El email debe ser único
                entity.Property(e => e.Password).IsRequired();
            });
        }
    }
}
