using Microsoft.EntityFrameworkCore;
using PruebaTecnica_Johan.Modelo;

namespace PruebaTecnica_Johan.Datos
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options): base(options) { }

        public DbSet<Producto> Productos { get; set; }
    }
}
