namespace academia.DTOs
{
    public class InscripcionDto
    {
        public int IdInsc { get; set; }
        public DateTime FechaInsc { get; set; }
        public string? Estado { get; set; }
        public EstudianteDto? Estudiante { get; set; }
        public ClaseDto? Clase { get; set; }
    }

    public class InscripcionCreateDto
    {
        public DateTime FechaInsc { get; set; }
        public string Estado { get; set; } = "Activa";
        public int IdAlumno { get; set; }
        public int IdClase { get; set; }
    }

    public class InscripcionUpdateDto
    {
        public DateTime FechaInsc { get; set; }
        public string Estado { get; set; } = "Activa";
        public int IdAlumno { get; set; }
        public int IdClase { get; set; }
    }
}