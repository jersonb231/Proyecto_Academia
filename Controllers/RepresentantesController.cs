using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using academia.Data;
using academia.Models;
using academia.DTOs;
using academia.Services;

namespace academia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepresentantesController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;

        public RepresentantesController(AcademiaContext context, IMappingService mappingService)
        {
            _context = context;
            _mappingService = mappingService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<RepresentanteDto>>>> GetRepresentantes()
        {
            try
            {
                var representantes = await _context.Representantes
                    .Include(r => r.Estudiante)
                    .ToListAsync();

                var representantesDto = representantes.Select(r => new RepresentanteDto
                {
                    IdRepre = r.IdRepre,
                    Nombre = r.Nombre,
                    Apellido = r.Apellido,
                    Telefono = r.Telefono,
                    Correo = r.Correo,
                    Parentesco = r.Parentesco,
                    IdAlumno = r.IdAlumno,
                    NombreEstudiante = r.Estudiante != null ? $"{r.Estudiante.Nombre} {r.Estudiante.Apellido}" : null
                });

                return Ok(new ApiResponse<IEnumerable<RepresentanteDto>>
                {
                    Success = true,
                    Data = representantesDto,
                    Message = "Representantes obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<IEnumerable<RepresentanteDto>>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<RepresentanteDto>>> GetRepresentante(int id)
        {
            try
            {
                var representante = await _context.Representantes
                    .Include(r => r.Estudiante)
                    .FirstOrDefaultAsync(r => r.IdRepre == id);

                if (representante == null)
                {
                    return NotFound(new ApiResponse<RepresentanteDto>
                    {
                        Success = false,
                        Message = "Representante no encontrado"
                    });
                }

                var representanteDto = new RepresentanteDto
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

                return Ok(new ApiResponse<RepresentanteDto>
                {
                    Success = true,
                    Data = representanteDto,
                    Message = "Representante obtenido exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<RepresentanteDto>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpGet("estudiante/{idEstudiante}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<RepresentanteDto>>>> GetRepresentantesPorEstudiante(int idEstudiante)
        {
            try
            {
                var representantes = await _context.Representantes
                    .Include(r => r.Estudiante)
                    .Where(r => r.IdAlumno == idEstudiante)
                    .ToListAsync();

                var representantesDto = representantes.Select(r => new RepresentanteDto
                {
                    IdRepre = r.IdRepre,
                    Nombre = r.Nombre,
                    Apellido = r.Apellido,
                    Telefono = r.Telefono,
                    Correo = r.Correo,
                    Parentesco = r.Parentesco,
                    IdAlumno = r.IdAlumno,
                    NombreEstudiante = r.Estudiante != null ? $"{r.Estudiante.Nombre} {r.Estudiante.Apellido}" : null
                });

                return Ok(new ApiResponse<IEnumerable<RepresentanteDto>>
                {
                    Success = true,
                    Data = representantesDto,
                    Message = "Representantes del estudiante obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<IEnumerable<RepresentanteDto>>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpGet("mis-estudiantes")]
        public async Task<ActionResult<ApiResponse<object>>> GetMisEstudiantes([FromQuery] string correo)
        {
            try
            {
                if (string.IsNullOrEmpty(correo))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "El correo es requerido"
                    });
                }

                // Buscar todos los registros de representante con ese correo
                var representantes = await _context.Representantes
                    .Include(r => r.Estudiante)
                        .ThenInclude(e => e.Inscripciones)
                            .ThenInclude(i => i.Clase)
                    .Include(r => r.Estudiante)
                        .ThenInclude(e => e.Cobros)
                    .Where(r => r.Correo == correo && r.Activo)
                    .ToListAsync();

                if (!representantes.Any())
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "No se encontraron estudiantes para este representante"
                    });
                }

                // Agrupar estudiantes únicos
                var estudiantesInfo = representantes
                    .Select(r => r.Estudiante)
                    .Distinct()
                    .Select(e => new
                    {
                        IdAlumno = e.IdAlumno,
                        Nombre = e.Nombre,
                        Apellido = e.Apellido,
                        NombreCompleto = e.NombreCompleto,
                        FechaNacimiento = e.FechaNacimientoAlu,
                        Edad = e.Edad,
                        Genero = e.Genero,
                        CondicionesMedicas = e.CondicionesMedAlu,
                        Activo = e.Activo,
                        ClasesActivas = e.Inscripciones.Count(i => i.Estado.ToLower() == "activa"),
                        ClasesInscritas = e.Inscripciones.Select(i => new
                        {
                            IdInscripcion = i.IdInsc,
                            IdClase = i.IdClase,
                            NombreClase = i.Clase.NombreClase,
                            Estado = i.Estado,
                            FechaInscripcion = i.FechaInsc
                        }).ToList(),
                        DeudaTotal = e.Cobros.Where(c => c.EstadoCobro == "pendiente").Sum(c => c.Monto),
                        TieneDeudas = e.Cobros.Any(c => c.EstadoCobro == "pendiente"),
                        Parentesco = representantes.FirstOrDefault(r => r.IdAlumno == e.IdAlumno)?.Parentesco ?? ""
                    })
                    .ToList();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = new
                    {
                        Representante = new
                        {
                            Nombre = representantes.First().Nombre,
                            Apellido = representantes.First().Apellido,
                            Correo = representantes.First().Correo,
                            Telefono = representantes.First().Telefono
                        },
                        TotalEstudiantes = estudiantesInfo.Count,
                        Estudiantes = estudiantesInfo
                    },
                    Message = "Estudiantes obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<RepresentanteDto>>> CreateRepresentante(RepresentanteCreateDto representanteCreateDto)
        {
            try
            {
                // Verificar que el estudiante existe
                var estudiante = await _context.Estudiantes.FindAsync(representanteCreateDto.IdAlumno);
                if (estudiante == null)
                {
                    return BadRequest(new ApiResponse<RepresentanteDto>
                    {
                        Success = false,
                        Message = "El estudiante especificado no existe"
                    });
                }

                var representante = new Representante
                {
                    Nombre = representanteCreateDto.Nombre,
                    Apellido = representanteCreateDto.Apellido,
                    Telefono = representanteCreateDto.Telefono,
                    Correo = representanteCreateDto.Correo,
                    Parentesco = representanteCreateDto.Parentesco,
                    IdAlumno = representanteCreateDto.IdAlumno
                };

                _context.Representantes.Add(representante);
                await _context.SaveChangesAsync();

                var representanteDto = new RepresentanteDto
                {
                    IdRepre = representante.IdRepre,
                    Nombre = representante.Nombre,
                    Apellido = representante.Apellido,
                    Telefono = representante.Telefono,
                    Correo = representante.Correo,
                    Parentesco = representante.Parentesco,
                    IdAlumno = representante.IdAlumno,
                    NombreEstudiante = $"{estudiante.Nombre} {estudiante.Apellido}"
                };

                return CreatedAtAction(nameof(GetRepresentante), new { id = representante.IdRepre }, 
                    new ApiResponse<RepresentanteDto>
                    {
                        Success = true,
                        Data = representanteDto,
                        Message = "Representante creado exitosamente"
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<RepresentanteDto>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<RepresentanteDto>>> UpdateRepresentante(int id, RepresentanteUpdateDto representanteUpdateDto)
        {
            try
            {
                var representante = await _context.Representantes
                    .Include(r => r.Estudiante)
                    .FirstOrDefaultAsync(r => r.IdRepre == id);

                if (representante == null)
                {
                    return NotFound(new ApiResponse<RepresentanteDto>
                    {
                        Success = false,
                        Message = "Representante no encontrado"
                    });
                }

                if (!string.IsNullOrEmpty(representanteUpdateDto.Nombre))
                    representante.Nombre = representanteUpdateDto.Nombre;
                if (!string.IsNullOrEmpty(representanteUpdateDto.Apellido))
                    representante.Apellido = representanteUpdateDto.Apellido;
                if (representanteUpdateDto.Telefono != null)
                    representante.Telefono = representanteUpdateDto.Telefono;
                if (representanteUpdateDto.Correo != null)
                    representante.Correo = representanteUpdateDto.Correo;
                if (!string.IsNullOrEmpty(representanteUpdateDto.Parentesco))
                    representante.Parentesco = representanteUpdateDto.Parentesco;

                await _context.SaveChangesAsync();

                var representanteDto = new RepresentanteDto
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

                return Ok(new ApiResponse<RepresentanteDto>
                {
                    Success = true,
                    Data = representanteDto,
                    Message = "Representante actualizado exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<RepresentanteDto>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteRepresentante(int id)
        {
            try
            {
                var representante = await _context.Representantes.FindAsync(id);
                if (representante == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Representante no encontrado"
                    });
                }

                _context.Representantes.Remove(representante);
                await _context.SaveChangesAsync();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Representante eliminado exitosamente"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Error interno del servidor: {ex.Message}"
                });
            }
        }
    }
}