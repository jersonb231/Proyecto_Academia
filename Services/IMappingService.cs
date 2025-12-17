using academia.Models;
using academia.DTOs;

namespace academia.Services
{
    public interface IMappingService
    {
        // Persona mappings
        PersonaDto ToDto(Persona persona);
        Persona ToEntity(PersonaCreateDto dto);
        void UpdateEntity(Persona persona, PersonaUpdateDto dto);

        // Estudiante mappings
        EstudianteDto ToDto(Estudiante estudiante);
        Estudiante ToEntity(EstudianteCreateDto dto);
        void UpdateEntity(Estudiante estudiante, EstudianteUpdateDto dto);

        // Clase mappings
        ClaseDto ToDto(Clase clase);
        Clase ToEntity(ClaseCreateDto dto);
        void UpdateEntity(Clase clase, ClaseUpdateDto dto);

        // Profesor mappings
        ProfesorDto ToDto(Profesor profesor);
        Profesor ToEntity(ProfesorCreateDto dto);
        void UpdateEntity(Profesor profesor, ProfesorUpdateDto dto);

        // EstiloDanza mappings
        EstiloDanzaDto ToDto(EstiloDanza estilo);
        EstiloDanza ToEntity(EstiloDanzaCreateDto dto);
        void UpdateEntity(EstiloDanza estilo, EstiloDanzaUpdateDto dto);

        // Asistencia mappings
        AsistenciaDto ToDto(Asistencia asistencia);
        Asistencia ToEntity(AsistenciaCreateDto dto);
        void UpdateEntity(Asistencia asistencia, AsistenciaUpdateDto dto);

        // Cobro mappings
        CobroDto ToDto(Cobro cobro);
        Cobro ToEntity(CobroCreateDto dto);
        void UpdateEntity(Cobro cobro, CobroUpdateDto dto);

        // Inscripcion mappings
        InscripcionDto ToDto(Inscripcion inscripcion);
        Inscripcion ToEntity(InscripcionCreateDto dto);
        void UpdateEntity(Inscripcion inscripcion, InscripcionUpdateDto dto);

        // Estado mappings
        EstadoDto ToDto(Estado estado);
        Estado ToEntity(EstadoCreateDto dto);
        void UpdateEntity(Estado estado, EstadoUpdateDto dto);

        // Representante mappings
        RepresentanteDto ToDto(Representante representante);
        Representante ToEntity(RepresentanteCreateDto dto);
        void UpdateEntity(Representante representante, RepresentanteUpdateDto dto);
    }
}