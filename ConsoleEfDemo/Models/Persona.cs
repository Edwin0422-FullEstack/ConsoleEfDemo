using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleEfDemo.Models
{
    // clase de dominio que se mapeara a una tabla
    [Table("Personas")]
    public class Persona
    {
        // llave primaria
        [Key]
        public int Id { get; set; }

        // campo requerido con longitud maxima
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // edad opcional
        public int? Edad { get; set; }
    }
}
