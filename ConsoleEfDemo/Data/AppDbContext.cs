using ConsoleEfDemo.Models;
using ConsoleEfDemo.Models.Mappings;
using Microsoft.EntityFrameworkCore;

namespace ConsoleEfDemo.Data
{
    // contexto principal para code first
    public class AppDbContext : DbContext
    {
        public DbSet<Persona> Personas => Set<Persona>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // conexion a sql server local
            optionsBuilder.UseSqlServer("Server=localhost;Database=DemoEF;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // aplicar configuraciones fluent api
            modelBuilder.ApplyConfiguration(new PersonaConfiguration());
        }
    }
}
