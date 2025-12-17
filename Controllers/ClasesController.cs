using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using academia.Data;
using academia.Models;
using academia.DTOs;
using academia.Services;
using System.Security.Claims;
using IAuthService = academia.Services.IAuthorizationService;

namespace academia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClasesController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;
        private readonly IAuthService _authService;

        public ClasesController(AcademiaContext context, IMappingService mappingService, IAuthService authService)
        {
            _context = context;
            _mappingService = mappingService;
            _authService = authService;
        }

        // GET: api/Clases
        [HttpGet]
        //http://localhost:5225/api/Clases
        public async Task<ActionResult<ApiResponse<PaginatedResponse<ClaseDto>>>> GetClases([FromQuery] PaginationParams pagination)
        {
            try
            {
                IQueryable<Clase> clasesQuery = _context.Clases
                    .Include(c => c.EstiloDanza)
                    .Include(c => c.Profesor)
                        .ThenInclude(p => p!.Persona)
                    .Include(c => c.Inscripciones);

                // Los administradores pueden ver todas las clases
                if (!await _authService.EsAdministrador(User))
                {
                    // Los profesores solo ven sus propias clases
                    var idProfesor = await _authService.ObtenerIdProfesor(User);
                    if (idProfesor == null)
                    {
                        return StatusCode(403, ApiResponse<PaginatedResponse<ClaseDto>>.ErrorResponse("No tiene permisos para ver clases"));
                    }

                    clasesQuery = clasesQuery.Where(c => c.IdProfesor == idProfesor);
                }

                var totalRecords = await clasesQuery.CountAsync();
                
                var clases = await clasesQuery
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var clasesDto = clases.Select(c => _mappingService.ToDto(c));

                var paginatedResponse = new PaginatedResponse<ClaseDto>
                {
                    Data = clasesDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<ClaseDto>>.SuccessResponse(paginatedResponse, "Clases obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<ClaseDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("{id}")]
        //http://localhost:5225/api/Clases/5
        public async Task<ActionResult<ApiResponse<ClaseDto>>> GetClase(int id)
        {
            try
            {
                var clase = await _context.Clases
                    .Include(c => c.EstiloDanza)
                    .Include(c => c.Profesor)
                        .ThenInclude(p => p!.Persona)
                    .Include(c => c.Inscripciones)
                    .FirstOrDefaultAsync(c => c.IdClase == id);

                if (clase == null)
                    return NotFound(ApiResponse<ClaseDto>.ErrorResponse("Clase no encontrada"));

                // Verificar permisos usando el servicio de autorización
                if (!await _authService.PuedeVerClase(User, id))
                {
                    return StatusCode(403, ApiResponse<ClaseDto>.ErrorResponse("No tiene permisos para ver esta clase"));
                }

                var claseDto = _mappingService.ToDto(clase);
                return Ok(ApiResponse<ClaseDto>.SuccessResponse(claseDto, "Clase obtenida exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ClaseDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        //http://localhost:5225/api/Clases
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ClaseDto>>> PostClase(ClaseCreateDto claseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ClaseDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                // Solo los administradores pueden crear clases
                if (!await _authService.EsAdministrador(User))
                {
                    return StatusCode(403, ApiResponse<ClaseDto>.ErrorResponse("Solo los administradores pueden crear clases"));
                }

                var clase = _mappingService.ToEntity(claseDto);
                _context.Clases.Add(clase);
                await _context.SaveChangesAsync();

                // Recargar con las relaciones incluidas
                await _context.Entry(clase)
                    .Reference(c => c.EstiloDanza)
                    .LoadAsync();
                await _context.Entry(clase)
                    .Reference(c => c.Profesor)
                    .LoadAsync();
                if (clase.Profesor != null)
                {
                    await _context.Entry(clase.Profesor)
                        .Reference(p => p.Persona)
                        .LoadAsync();
                }

                var responseDto = _mappingService.ToDto(clase);
                return CreatedAtAction(nameof(GetClase), new { id = clase.IdClase }, 
                    ApiResponse<ClaseDto>.SuccessResponse(responseDto, "Clase creada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ClaseDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Clases/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ClaseDto>>> PutClase(int id, ClaseUpdateDto claseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ClaseDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                // Solo los administradores pueden actualizar clases
                if (!await _authService.PuedeModificarClase(User, id))
                {
                    return StatusCode(403, ApiResponse<ClaseDto>.ErrorResponse("No tiene permisos para modificar esta clase"));
                }

                var clase = await _context.Clases
                    .Include(c => c.EstiloDanza)
                    .Include(c => c.Profesor)
                        .ThenInclude(p => p!.Persona)
                    .Include(c => c.Inscripciones)
                    .FirstOrDefaultAsync(c => c.IdClase == id);

                if (clase == null)
                    return NotFound(ApiResponse<ClaseDto>.ErrorResponse("Clase no encontrada"));

                _mappingService.UpdateEntity(clase, claseDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(clase);
                return Ok(ApiResponse<ClaseDto>.SuccessResponse(responseDto, "Clase actualizada exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClaseExists(id))
                    return NotFound(ApiResponse<ClaseDto>.ErrorResponse("Clase no encontrada"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ClaseDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Clases/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object?>>> DeleteClase(int id)
        {
            try
            {
                // Solo los administradores pueden eliminar clases
                if (!await _authService.EsAdministrador(User))
                {
                    return StatusCode(403, ApiResponse<object>.ErrorResponse("Solo los administradores pueden eliminar clases"));
                }

                var clase = await _context.Clases.FindAsync(id);
                if (clase == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Clase no encontrada"));

                _context.Clases.Remove(clase);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Clase eliminada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Clases/profesor/{profesorId}
        [HttpGet("profesor/{profesorId}")]
        //http://localhost:5225/api/Clases/profesor/1
        public async Task<ActionResult<ApiResponse<IEnumerable<ClaseDto>>>> GetClasesByProfesor(int profesorId)
        {
            try
            {
                // Los administradores pueden ver las clases de cualquier profesor
                if (!await _authService.EsAdministrador(User))
                {
                    // Los profesores solo pueden ver sus propias clases
                    var idProfesor = await _authService.ObtenerIdProfesor(User);
                    if (idProfesor == null || idProfesor != profesorId)
                    {
                        return StatusCode(403, ApiResponse<IEnumerable<ClaseDto>>.ErrorResponse("No tiene permisos para ver las clases de este profesor"));
                    }
                }

                var clases = await _context.Clases
                    .Include(c => c.EstiloDanza)
                    .Include(c => c.Profesor)
                        .ThenInclude(p => p!.Persona)
                    .Include(c => c.Inscripciones)
                    .Where(c => c.IdProfesor == profesorId)
                    .ToListAsync();

                var clasesDto = clases.Select(c => _mappingService.ToDto(c));
                return Ok(ApiResponse<IEnumerable<ClaseDto>>.SuccessResponse(clasesDto, "Clases del profesor obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<ClaseDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Clases/{id}/estudiantes
        [HttpGet("{id}/estudiantes")]
        //http://localhost:5225/api/Clases/1/estudiantes
        public async Task<ActionResult<ApiResponse<IEnumerable<EstudianteDto>>>> GetEstudiantesByClase(int id)
        {
            try
            {
                // Verificar que la clase existe
                var clase = await _context.Clases.FindAsync(id);
                if (clase == null)
                    return NotFound(ApiResponse<IEnumerable<EstudianteDto>>.ErrorResponse("Clase no encontrada"));

                // Verificar permisos para ver la clase
                if (!await _authService.PuedeVerClase(User, id))
                {
                    return StatusCode(403, ApiResponse<IEnumerable<EstudianteDto>>.ErrorResponse("No tiene permisos para ver los estudiantes de esta clase"));
                }

                // Obtener estudiantes inscritos activamente en la clase
                var estudiantes = await _context.Inscripciones
                    .Include(i => i.Estudiante)
                    .Where(i => i.IdClase == id && i.Estado.ToLower() == "activa")
                    .Select(i => i.Estudiante!)
                    .ToListAsync();

                var estudiantesDto = estudiantes.Select(e => _mappingService.ToDto(e));
                return Ok(ApiResponse<IEnumerable<EstudianteDto>>.SuccessResponse(estudiantesDto, "Estudiantes de la clase obtenidos exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<EstudianteDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Clases/estadisticas
        [HttpGet("estadisticas")]
        //http://localhost:5225/api/Clases/estadisticas
        public async Task<ActionResult<ApiResponse<object>>> GetEstadisticasClases()
        {
            try
            {
                IQueryable<Clase> clasesQuery = _context.Clases
                    .Include(c => c.Inscripciones);

                // Los administradores ven estadísticas de todas las clases
                if (!await _authService.EsAdministrador(User))
                {
                    // Los profesores solo ven estadísticas de sus propias clases
                    var idProfesor = await _authService.ObtenerIdProfesor(User);
                    if (idProfesor == null)
                    {
                        return StatusCode(403, ApiResponse<object>.ErrorResponse("No tiene permisos para ver estadísticas"));
                    }

                    clasesQuery = clasesQuery.Where(c => c.IdProfesor == idProfesor);
                }

                var clases = await clasesQuery.ToListAsync();
                
                var estadisticas = new
                {
                    TotalClases = clases.Count,
                    ClasesActivas = clases.Count(c => c.Activa),
                    TotalEstudiantes = clases.Sum(c => c.EstudiantesInscritos),
                    CapacidadTotal = clases.Sum(c => c.CapacidadMax),
                    CuposDisponibles = clases.Sum(c => c.CuposDisponibles),
                    PorcentajeOcupacion = clases.Sum(c => c.CapacidadMax) > 0 
                        ? Math.Round((double)clases.Sum(c => c.EstudiantesInscritos) / clases.Sum(c => c.CapacidadMax) * 100, 2)
                        : 0,
                    ClasesPorEstilo = clases
                        .GroupBy(c => c.IdEstilo)
                        .Select(g => new
                        {
                            IdEstilo = g.Key,
                            CantidadClases = g.Count(),
                            EstudiantesInscritos = g.Sum(c => c.EstudiantesInscritos)
                        })
                        .ToList()
                };

                return Ok(ApiResponse<object>.SuccessResponse(estadisticas, "Estadísticas obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        private bool ClaseExists(int id)
        {
            return _context.Clases.Any(e => e.IdClase == id);
        }
    }
}
