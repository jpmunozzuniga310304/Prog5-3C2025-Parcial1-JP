using Microsoft.EntityFrameworkCore;
using Prog5_3C2025_Parcial1.Models;

namespace Prog5_3C2025_Parcial1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 
        }
        public DbSet<Usuarios> Usuarios { get; set; } = default!;
        public DbSet<Autores> Autores { get; set; } = default!;
        public DbSet<AutoresLibros> AutoresLibros { get; set; } = default!;
        public DbSet<Categorias> Categorias { get; set; } = default!;
        public DbSet<Libros> Libros { get; set; } = default!;
        public DbSet<Prestamos> Prestamos { get; set; } = default!;

    }
}
