using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleEfDemo.Models.Mappings
{
    // configuracion fluent api (code first)
    public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
    {
        public void Configure(EntityTypeBuilder<Persona> builder)
        {
            // nombre de la tabla
            builder.ToTable("Personas");

            // clave primaria
            builder.HasKey(p => p.Id);

            // propiedades y restricciones
            builder.Property(p => p.Nombre)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(p => p.Edad)
                   .HasColumnType("int");
        }
    }
}
