using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace academia.Models
{
    [Table("persona")]
    public class Persona
    {
        [Key]
        [Column("id_persona")]
        public int IdPersona { get; set; }
        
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
        
        [Required]
        [StringLength(50)]
        [Column("tipo_persona")]
        public string TipoPersona { get; set; } = "administrador";
        
        [Column("contraseña")]
        public string? Contraseña { get; set; }
        
        [Column("fecha_nacimiento")]
        public DateTime? FechaNacimiento { get; set; }
        
        [StringLength(10)]
        [Column("genero")]
        public string? Genero { get; set; }
        
        [Column("direccion")]
        public string? Direccion { get; set; }
        
        [StringLength(20)]
        [Column("cedula")]
        public string? Cedula { get; set; }
        
        [Column("condiciones_medicas")]
        public string? CondicionesMedicas { get; set; }
        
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
        public int? Edad => FechaNacimiento?.Year != null 
            ? DateTime.UtcNow.Year - FechaNacimiento.Value.Year 
            : null;
        
        [NotMapped]
        public bool EsAdministrador => TipoPersona == "administrador";

        // Navegación - Solo para usuarios del sistema
        public ICollection<Profesor> Profesores { get; set; } = new List<Profesor>();
        public ICollection<Estado> Estados { get; set; } = new List<Estado>();
    }
}