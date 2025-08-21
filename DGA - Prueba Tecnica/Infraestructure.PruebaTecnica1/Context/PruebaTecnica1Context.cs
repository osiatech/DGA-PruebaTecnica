

using Domain.DGA.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.PruebaTecnica1.Context
{
    public class PruebaTecnica1Context : DbContext
    {
        public PruebaTecnica1Context(DbContextOptions<PruebaTecnica1Context> options) : base(options) {}

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
    }
}
