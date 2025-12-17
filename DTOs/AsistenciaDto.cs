namespace academia.DTOs
{
    public class AsistenciaDto
    {
        public int IdAsist { get; set; }
        public DateTime FechaAsis { get; set; }
        public string? EstadoAsis { get; set; }
        public EstudianteDto? Estudiante { get; set; }
        public ClaseDto? Clase { get; set; }
    }

    public class AsistenciaCreateDto
    {
        public DateTime FechaAsis { get; set; }
        public string EstadoAsis { get; set; } = "presente";
        public int IdAlumno { get; set; }
        public int IdClase { get; set; }
    }

    public class AsistenciaUpdateDto
    {
        public DateTime FechaAsis { get; set; }
        public string EstadoAsis { get; set; } = "presente";
        public int IdAlumno { get; set; }
        public int IdClase { get; set; }
    }
}