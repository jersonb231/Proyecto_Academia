namespace academia.DTOs
{
    public class CobroDto
    {
        public int IdCobro { get; set; }
        public decimal Monto { get; set; }
        public DateTime? FechaPago { get; set; }
        public string? MetodoPago { get; set; }
        public string? MesCorrespondiente { get; set; }
        public string? EstadoCobro { get; set; }
        public EstudianteDto? Estudiante { get; set; }
    }

    public class CobroCreateDto
    {
        public decimal Monto { get; set; }
        public DateTime? FechaPago { get; set; }
        public string? MetodoPago { get; set; }
        public string MesCorrespondiente { get; set; } = null!;
        public string EstadoCobro { get; set; } = "pendiente";
        public int IdAlumno { get; set; }
    }

    public class CobroUpdateDto
    {
        public decimal Monto { get; set; }
        public DateTime? FechaPago { get; set; }
        public string? MetodoPago { get; set; }
        public string? MesCorrespondiente { get; set; }
        public string? EstadoCobro { get; set; }
    }
}