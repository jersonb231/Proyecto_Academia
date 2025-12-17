using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace academia.Models
{
    [Table("representante")]
    public class Representante
    {
        [Key]
        [Column("id_repre")]
        public int IdRepre { get; set; }
        
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Column("nombre")]
        public string Nombre { get; set; } = null!;
        
        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        [Column("apellido")]
        public string Apellido { get; set; } = null!;
        
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [Column("telefono")]
        public string? Telefono { get; set; }
        
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [StringLength(255, ErrorMessage = "El correo no puede exceder 255 caracteres")]
        [Column("correo")]
        public string? Correo { get; set; }
        
        [Required(ErrorMessage = "El parentesco es requerido")]
        [StringLength(50)]
        [Column("parentesco")]
        public string Parentesco { get; set; } = null!;
        
        [Column("activo")]
        public bool Activo { get; set; } = true;
        
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relaciones
        [Required]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }

        // Navegación
        [ForeignKey("IdAlumno")]
        public Estudiante Estudiante { get; set; } = null!;

        // Propiedades calculadas
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
