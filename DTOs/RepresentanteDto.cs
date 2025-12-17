namespace academia.DTOs
{
    public class RepresentanteDto
    {
        public int IdRepre { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Parentesco { get; set; } = null!;
        public int IdAlumno { get; set; }
        public string? NombreEstudiante { get; set; }
    }

    public class RepresentanteCreateDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Parentesco { get; set; } = null!;
        public int IdAlumno { get; set; }
    }

    public class RepresentanteUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Parentesco { get; set; }
    }
}