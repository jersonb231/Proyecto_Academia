using academia.Models;
using academia.DTOs;

namespace academia.Services
{
    public class MappingService : IMappingService
    {
        // Persona mappings (solo usuarios del sistema)
        public PersonaDto ToDto(Persona persona)
        {
            return new PersonaDto
            {
                IdPersona = persona.IdPersona,
                Nombre = persona.Nombre,
                Apellido = persona.Apellido,
                Telefono = persona.Telefono,
                Correo = persona.Correo,
                TipoPersona = persona.TipoPersona
            };
        }

        public Persona ToEntity(PersonaCreateDto dto)
        {
            return new Persona
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                TipoPersona = dto.TipoPersona,
                Contraseña = dto.Contraseña // Se hasheará en el controlador
            };
        }

        public void UpdateEntity(Persona persona, PersonaUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nombre))
                persona.Nombre = dto.Nombre;
            if (!string.IsNullOrEmpty(dto.Apellido))
                persona.Apellido = dto.Apellido;
            if (dto.Telefono != null)
                persona.Telefono = dto.Telefono;
            if (!string.IsNullOrEmpty(dto.TipoPersona))
                persona.TipoPersona = dto.TipoPersona;
        }

        // Estudiante mappings (ahora con datos propios)
        public EstudianteDto ToDto(Estudiante estudiante)
        {
            return new EstudianteDto
            {
                IdAlumno = estudiante.IdAlumno,
                Nombre = estudiante.Nombre,
                Apellido = estudiante.Apellido,
                FechaNacimientoAlu = estudiante.FechaNacimientoAlu,
                Genero = estudiante.Genero,
                CondicionesMedAlu = estudiante.CondicionesMedAlu,
                Representantes = estudiante.Representantes?.Select(r => new RepresentanteDto
                {
                    IdRepre = r.IdRepre,
                    Nombre = r.Nombre,
                    Apellido = r.Apellido,
                    Telefono = r.Telefono,
                    Correo = r.Correo,
                    Parentesco = r.Parentesco,
                    IdAlumno = r.IdAlumno
                }).ToList()
            };
        }

        public Estudiante ToEntity(EstudianteCreateDto dto)
        {
            var estudiante = new Estudiante
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                FechaNacimientoAlu = dto.FechaNacimientoAlu.HasValue ? DateTime.SpecifyKind(dto.FechaNacimientoAlu.Value, DateTimeKind.Utc) : null,
                Genero = dto.Genero,
                CondicionesMedAlu = dto.CondicionesMedAlu
            };

            if (dto.Representantes != null && dto.Representantes.Any())
            {
                estudiante.Representantes = dto.Representantes.Select(r => new Representante
                {
                    Nombre = r.Nombre,
                    Apellido = r.Apellido,
                    Telefono = r.Telefono,
                    Correo = r.Correo,
                    Parentesco = r.Parentesco
                }).ToList();
            }

            return estudiante;
        }

        public void UpdateEntity(Estudiante estudiante, EstudianteUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nombre))
                estudiante.Nombre = dto.Nombre;
            if (!string.IsNullOrEmpty(dto.Apellido))
                estudiante.Apellido = dto.Apellido;
            if (dto.FechaNacimientoAlu.HasValue)
                estudiante.FechaNacimientoAlu = DateTime.SpecifyKind(dto.FechaNacimientoAlu.Value, DateTimeKind.Utc);
            if (!string.IsNullOrEmpty(dto.Genero))
                estudiante.Genero = dto.Genero;
            if (!string.IsNullOrEmpty(dto.CondicionesMedAlu))
                estudiante.CondicionesMedAlu = dto.CondicionesMedAlu;
        }

        // Clase mappings
        public ClaseDto ToDto(Clase clase)
        {
            return new ClaseDto
            {
                IdClase = clase.IdClase,
                NombreClase = clase.NombreClase,
                DiaSemana = clase.DiaSemana,
                Hora = clase.Hora,
                DuracionMinutos = clase.DuracionMinutos,
                CapacidadMax = clase.CapacidadMax,
                PrecioMensuClas = clase.PrecioMensuClas,
                Activa = clase.Activa,
                Profesor = clase.Profesor != null ? ToDto(clase.Profesor) : null,
                EstiloDanza = clase.EstiloDanza != null ? ToDto(clase.EstiloDanza) : null,
                
                // Propiedades calculadas para conteo de estudiantes
                EstudiantesInscritos = clase.EstudiantesInscritos,
                CuposDisponibles = clase.CuposDisponibles,
                TieneCuposDisponibles = clase.TieneCuposDisponibles
            };
        }

        public Clase ToEntity(ClaseCreateDto dto)
        {
            return new Clase
            {
                NombreClase = dto.NombreClase,
                DiaSemana = dto.DiaSemana,
                Hora = dto.Hora,
                DuracionMinutos = dto.DuracionMinutos,
                CapacidadMax = dto.CapacidadMax,
                PrecioMensuClas = dto.PrecioMensuClas,
                IdProfesor = dto.IdProfesor,
                IdEstilo = dto.IdEstilo
            };
        }

        public void UpdateEntity(Clase clase, ClaseUpdateDto dto)
        {
            clase.NombreClase = dto.NombreClase;
            clase.DiaSemana = dto.DiaSemana;
            clase.Hora = dto.Hora;
            clase.DuracionMinutos = dto.DuracionMinutos;
            clase.CapacidadMax = dto.CapacidadMax;
            clase.PrecioMensuClas = dto.PrecioMensuClas;
            clase.IdProfesor = dto.IdProfesor;
            clase.IdEstilo = dto.IdEstilo;
        }

        // Profesor mappings
        public ProfesorDto ToDto(Profesor profesor)
        {
            return new ProfesorDto
            {
                IdProfesor = profesor.IdProfesor,
                Nombre = profesor.Nombre,
                Apellido = profesor.Apellido,
                Telefono = profesor.Telefono,
                Correo = profesor.Correo,
                Especialidad = profesor.Especialidad,
                FechaContrato = profesor.FechaContrato,
                SalarioBase = profesor.SalarioBase,
                Activo = profesor.Activo
            };
        }

        public Profesor ToEntity(ProfesorCreateDto dto)
        {
            return new Profesor
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                Especialidad = dto.Especialidad,
                FechaContrato = dto.FechaContrato.HasValue ? DateTime.SpecifyKind(dto.FechaContrato.Value, DateTimeKind.Utc) : null,
                SalarioBase = dto.SalarioBase,
                IdPersona = dto.IdPersona
            };
        }

        public void UpdateEntity(Profesor profesor, ProfesorUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nombre))
                profesor.Nombre = dto.Nombre;
            if (!string.IsNullOrEmpty(dto.Apellido))
                profesor.Apellido = dto.Apellido;
            if (dto.Telefono != null)
                profesor.Telefono = dto.Telefono;
            if (!string.IsNullOrEmpty(dto.Correo))
                profesor.Correo = dto.Correo;
            if (!string.IsNullOrEmpty(dto.Especialidad))
                profesor.Especialidad = dto.Especialidad;
            if (dto.FechaContrato.HasValue)
                profesor.FechaContrato = DateTime.SpecifyKind(dto.FechaContrato.Value, DateTimeKind.Utc);
            if (dto.SalarioBase.HasValue)
                profesor.SalarioBase = dto.SalarioBase;
        }

        // EstiloDanza mappings
        public EstiloDanzaDto ToDto(EstiloDanza estilo)
        {
            return new EstiloDanzaDto
            {
                IdEstilo = estilo.IdEstilo,
                NombreEsti = estilo.NombreEsti,
                Descripcion = estilo.Descripcion,
                NivelDificultad = estilo.NivelDificultad,
                EdadMinima = estilo.EdadMinima,
                EdadMaxima = estilo.EdadMaxima,
                Activo = estilo.Activo,
                PrecioBase = estilo.PrecioBase
            };
        }

        public EstiloDanza ToEntity(EstiloDanzaCreateDto dto)
        {
            return new EstiloDanza
            {
                NombreEsti = dto.NombreEsti,
                Descripcion = dto.Descripcion,
                NivelDificultad = dto.NivelDificultad,
                EdadMinima = dto.EdadMinima,
                EdadMaxima = dto.EdadMaxima,
                Activo = dto.Activo,
                PrecioBase = dto.PrecioBase
            };
        }

        public void UpdateEntity(EstiloDanza estilo, EstiloDanzaUpdateDto dto)
        {
            estilo.NombreEsti = dto.NombreEsti;
            estilo.Descripcion = dto.Descripcion;
            estilo.NivelDificultad = dto.NivelDificultad;
            estilo.EdadMinima = dto.EdadMinima;
            estilo.EdadMaxima = dto.EdadMaxima;
            estilo.Activo = dto.Activo;
            estilo.PrecioBase = dto.PrecioBase;
        }

        // Asistencia mappings
        public AsistenciaDto ToDto(Asistencia asistencia)
        {
            return new AsistenciaDto
            {
                IdAsist = asistencia.IdAsist,
                FechaAsis = asistencia.FechaAsis,
                EstadoAsis = asistencia.EstadoAsis,
                Estudiante = asistencia.Estudiante != null ? ToDto(asistencia.Estudiante) : null,
                Clase = asistencia.Clase != null ? ToDto(asistencia.Clase) : null
            };
        }

        public Asistencia ToEntity(AsistenciaCreateDto dto)
        {
            return new Asistencia
            {
                FechaAsis = DateTime.SpecifyKind(dto.FechaAsis, DateTimeKind.Utc),
                EstadoAsis = dto.EstadoAsis,
                IdAlumno = dto.IdAlumno,
                IdClase = dto.IdClase
            };
        }

        public void UpdateEntity(Asistencia asistencia, AsistenciaUpdateDto dto)
        {
            asistencia.FechaAsis = DateTime.SpecifyKind(dto.FechaAsis, DateTimeKind.Utc);
            asistencia.EstadoAsis = dto.EstadoAsis;
            asistencia.IdAlumno = dto.IdAlumno;
            asistencia.IdClase = dto.IdClase;
        }

        // Cobro mappings
        public CobroDto ToDto(Cobro cobro)
        {
            return new CobroDto
            {
                IdCobro = cobro.IdCobro,
                Monto = cobro.Monto,
                FechaPago = cobro.FechaPago,
                MetodoPago = cobro.MetodoPago,
                MesCorrespondiente = cobro.MesCorrespondiente,
                EstadoCobro = cobro.EstadoCobro,
                Estudiante = cobro.Estudiante != null ? ToDto(cobro.Estudiante) : null
            };
        }

        public Cobro ToEntity(CobroCreateDto dto)
        {
            return new Cobro
            {
                Monto = dto.Monto,
                FechaPago = dto.FechaPago.HasValue ? DateTime.SpecifyKind(dto.FechaPago.Value, DateTimeKind.Utc) : null,
                MetodoPago = dto.MetodoPago,
                MesCorrespondiente = dto.MesCorrespondiente,
                EstadoCobro = dto.EstadoCobro,
                IdAlumno = dto.IdAlumno
            };
        }

        public void UpdateEntity(Cobro cobro, CobroUpdateDto dto)
        {
            cobro.Monto = dto.Monto;
            cobro.FechaPago = dto.FechaPago.HasValue ? DateTime.SpecifyKind(dto.FechaPago.Value, DateTimeKind.Utc) : null;
            cobro.MetodoPago = dto.MetodoPago;
            cobro.MesCorrespondiente = dto.MesCorrespondiente;
            cobro.EstadoCobro = dto.EstadoCobro;
        }

        // Inscripcion mappings
        public InscripcionDto ToDto(Inscripcion inscripcion)
        {
            return new InscripcionDto
            {
                IdInsc = inscripcion.IdInsc,
                FechaInsc = inscripcion.FechaInsc,
                Estado = inscripcion.Estado,
                Estudiante = inscripcion.Estudiante != null ? ToDto(inscripcion.Estudiante) : null,
                Clase = inscripcion.Clase != null ? ToDto(inscripcion.Clase) : null
            };
        }

        public Inscripcion ToEntity(InscripcionCreateDto dto)
        {
            return new Inscripcion
            {
                FechaInsc = DateTime.SpecifyKind(dto.FechaInsc, DateTimeKind.Utc),
                Estado = dto.Estado,
                IdAlumno = dto.IdAlumno,
                IdClase = dto.IdClase
            };
        }

        public void UpdateEntity(Inscripcion inscripcion, InscripcionUpdateDto dto)
        {
            inscripcion.FechaInsc = DateTime.SpecifyKind(dto.FechaInsc, DateTimeKind.Utc);
            inscripcion.Estado = dto.Estado;
            inscripcion.IdAlumno = dto.IdAlumno;
            inscripcion.IdClase = dto.IdClase;
        }

        // Estado mappings
        public EstadoDto ToDto(Estado estado)
        {
            return new EstadoDto
            {
                IdEstado = estado.IdEstado,
                FechaCreacion = estado.FechaCreacion,
                FechaActualizacion = estado.FechaActualizacion,
                NoAsisto = estado.NoAsisto,
                Retirado = estado.Retirado,
                Activo = estado.Activo,
                Persona = estado.Persona != null ? ToDto(estado.Persona) : null
            };
        }

        public Estado ToEntity(EstadoCreateDto dto)
        {
            return new Estado
            {
                FechaCreacion = DateTime.SpecifyKind(dto.FechaCreacion, DateTimeKind.Utc),
                FechaActualizacion = DateTime.SpecifyKind(dto.FechaActualizacion, DateTimeKind.Utc),
                NoAsisto = dto.NoAsisto,
                Retirado = dto.Retirado,
                Activo = dto.Activo,
                IdPersona = dto.IdPersona
            };
        }

        public void UpdateEntity(Estado estado, EstadoUpdateDto dto)
        {
            estado.FechaActualizacion = DateTime.SpecifyKind(dto.FechaActualizacion, DateTimeKind.Utc);
            estado.NoAsisto = dto.NoAsisto;
            estado.Retirado = dto.Retirado;
            estado.Activo = dto.Activo;
        }

        // Representante mappings (ahora con datos completos)
        public RepresentanteDto ToDto(Representante representante)
        {
            return new RepresentanteDto
            {
                IdRepre = representante.IdRepre,
                Nombre = representante.Nombre,
                Apellido = representante.Apellido,
                Telefono = representante.Telefono,
                Correo = representante.Correo,
                Parentesco = representante.Parentesco,
                IdAlumno = representante.IdAlumno,
                NombreEstudiante = representante.Estudiante != null ? $"{representante.Estudiante.Nombre} {representante.Estudiante.Apellido}" : null
            };
        }

        public Representante ToEntity(RepresentanteCreateDto dto)
        {
            return new Representante
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                Parentesco = dto.Parentesco,
                IdAlumno = dto.IdAlumno
            };
        }

        public void UpdateEntity(Representante representante, RepresentanteUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Nombre))
                representante.Nombre = dto.Nombre;
            if (!string.IsNullOrEmpty(dto.Apellido))
                representante.Apellido = dto.Apellido;
            if (dto.Telefono != null)
                representante.Telefono = dto.Telefono;
            if (dto.Correo != null)
                representante.Correo = dto.Correo;
            if (!string.IsNullOrEmpty(dto.Parentesco))
                representante.Parentesco = dto.Parentesco;
        }
    }
}