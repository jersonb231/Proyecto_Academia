namespace academia.DTOs
{
    public class PersonaDto
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string Correo { get; set; } = null!;
        public string TipoPersona { get; set; } = null!; // 'administrador', etc.
        // Nota: No incluimos la contraseña por seguridad
    }

    public class PersonaCreateDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string Correo { get; set; } = null!;
        public string TipoPersona { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
    }

    public class PersonaUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Telefono { get; set; }
        public string? TipoPersona { get; set; }
        // Nota: No permitimos actualizar email o contraseña por este endpoint
    }
}