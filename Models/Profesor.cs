using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace academia.Models
{
    [Table("profesor")]
    public class Profesor
    {
        [Key]
        [Column("id_profesor")]
        public int IdProfesor { get; set; }
        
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
        
        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [StringLength(255, ErrorMessage = "El correo no puede exceder 255 caracteres")]
        [Column("correo")]
        public string Correo { get; set; } = null!;
        
        [Column("especialidad")]
        public string? Especialidad { get; set; }
        
        [Column("fecha_contrato")]
        public DateTime? FechaContrato { get; set; }
        
        [Column("salario_base")]
        [Range(0, double.MaxValue)]
        public decimal? SalarioBase { get; set; }
        
        [Column("contraseña")]
        public string? Contraseña { get; set; }
        
        [Column("activo")]
        public bool Activo { get; set; } = true;
        
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        [Column("fecha_actualizacion")]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

        // Relación opcional con Persona (para login del sistema)
        [Column("id_persona")]
        public int? IdPersona { get; set; }

        // Navegación
        [ForeignKey("IdPersona")]
        public Persona? Persona { get; set; }
        
        public ICollection<Clase> Clases { get; set; } = new List<Clase>();

        // Propiedades calculadas
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
        
        [NotMapped]
        public int ClasesActivas => Clases?.Count(c => c.Activa) ?? 0;
        
        [NotMapped]
        public int TotalEstudiantes => Clases?.SelectMany(c => c.Inscripciones).Count(i => i.Estado.ToLower() == "activa") ?? 0;
        
        [NotMapped]
        public decimal IngresosMensuales => Clases?.Where(c => c.Activa).Sum(c => c.PrecioMensuClas * c.EstudiantesInscritos) ?? 0;
    }
}