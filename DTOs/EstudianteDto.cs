namespace academia.DTOs
{
    public class EstudianteDto
    {
        public int IdAlumno { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public DateTime? FechaNacimientoAlu { get; set; }
        public string? Genero { get; set; }
        public string? CondicionesMedAlu { get; set; }
        public List<RepresentanteDto>? Representantes { get; set; }
    }

    public class EstudianteCreateDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public DateTime? FechaNacimientoAlu { get; set; }
        public string? Genero { get; set; }
        public string? CondicionesMedAlu { get; set; }
        public List<RepresentanteCreateDto>? Representantes { get; set; }
    }

    public class EstudianteUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime? FechaNacimientoAlu { get; set; }
        public string? Genero { get; set; }
        public string? CondicionesMedAlu { get; set; }
    }
}