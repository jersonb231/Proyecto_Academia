namespace academia.DTOs
{
    public class ProfesorDto
    {
        public int IdProfesor { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string Correo { get; set; } = null!;
        public string? Especialidad { get; set; }
        public DateTime? FechaContrato { get; set; }
        public decimal? SalarioBase { get; set; }
        public bool Activo { get; set; }
    }

    public class ProfesorCreateDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string Correo { get; set; } = null!;
        public string? Especialidad { get; set; }
        public DateTime? FechaContrato { get; set; }
        public decimal? SalarioBase { get; set; }
        public int? IdPersona { get; set; }
        public string? Contraseña { get; set; }
    }

    public class ProfesorUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Especialidad { get; set; }
        public DateTime? FechaContrato { get; set; }
        public decimal? SalarioBase { get; set; }
        public string? Contraseña { get; set; }
    }
}