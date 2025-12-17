using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace academia.Models
{
    [Table("estudiante")]
    public class Estudiante
    {
        [Key]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }
        
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Column("nombre")]
        public string Nombre { get; set; } = null!;
        
        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        [Column("apellido")]
        public string Apellido { get; set; } = null!;
        
        [Column("fecha_nacimiento_alu")]
        public DateTime? FechaNacimientoAlu { get; set; }
        
        [StringLength(10)]
        [Column("genero")]
        public string? Genero { get; set; }
        
        [Column("condiciones_med_alu")]
        public string? CondicionesMedAlu { get; set; }
        
        [Column("activo")]
        public bool Activo { get; set; } = true;
        
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        
        [Column("fecha_actualizacion")]
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

        // Propiedades calculadas
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
        
        [NotMapped]
        public int? Edad => FechaNacimientoAlu?.Year != null 
            ? DateTime.UtcNow.Year - FechaNacimientoAlu.Value.Year 
            : null;

        // Navegación
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
        public ICollection<Cobro> Cobros { get; set; } = new List<Cobro>();
        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public ICollection<Representante> Representantes { get; set; } = new List<Representante>();

        // Propiedades calculadas adicionales
        [NotMapped]
        public int ClasesInscritas => Inscripciones?.Count(i => i.Estado.ToLower() == "activa") ?? 0;
        
        [NotMapped]
        public decimal DeudaTotal => Cobros?.Where(c => c.EstadoCobro == "pendiente").Sum(c => c.Monto) ?? 0;
        
        [NotMapped]
        public bool TieneDeudas => DeudaTotal > 0;
        
        [NotMapped]
        public Representante? RepresentantePrincipal => Representantes?.FirstOrDefault(r => r.Parentesco.ToLower() == "padre" || r.Parentesco.ToLower() == "madre");
    }
}