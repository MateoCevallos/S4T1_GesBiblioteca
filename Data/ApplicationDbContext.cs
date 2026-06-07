using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using S4T1_GesBiblioteca.Models;

namespace S4T1_GesBiblioteca.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CategoriaModel> Categorias { get; set; }
        public DbSet<EmpleadoModel> Empleado { get; set; }
        public DbSet<LibroModel> Libro { get; set; }
        public  DbSet<PrestamoModel> Prestamo { get; set; }
        public DbSet<UsuarioModel> Usuario { get; set; }
    }
}
