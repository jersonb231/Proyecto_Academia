using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using academia.Data;
using academia.Models;
using academia.DTOs;
using academia.Services;
using IAuthService = academia.Services.IAuthorizationService;

namespace academia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AsistenciasController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;
        private readonly IAuthService _authService;

        public AsistenciasController(AcademiaContext context, IMappingService mappingService, IAuthService authService)
        {
            _context = context;
            _mappingService = mappingService;
            _authService = authService;
        }

        [HttpGet]
        //http://localhost:5225/api/Asistencias
        public async Task<ActionResult<ApiResponse<PaginatedResponse<AsistenciaDto>>>> Get([FromQuery] PaginationParams pagination)
        {
            try
            {
                IQueryable<Asistencia> asistenciasQuery = _context.Asistencias
                    .Include(a => a.Estudiante)
                    .Include(a => a.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .Include(a => a.Clase)
                        .ThenInclude(c => c!.Profesor);

                // Los administradores pueden ver todas las asistencias
                if (!await _authService.EsAdministrador(User))
                {
                    // Los profesores solo ven asistencias de sus clases
                    var idProfesor = await _authService.ObtenerIdProfesor(User);
                    if (idProfesor == null)
                    {
                        return StatusCode(403, ApiResponse<PaginatedResponse<AsistenciaDto>>.ErrorResponse("No tiene permisos para ver asistencias"));
                    }

                    asistenciasQuery = asistenciasQuery.Where(a => a.Clase!.IdProfesor == idProfesor);
                }

                var totalRecords = await asistenciasQuery.CountAsync();
                var asistencias = await asistenciasQuery
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var asistenciasDto = asistencias.Select(a => _mappingService.ToDto(a));
                var paginatedResponse = new PaginatedResponse<AsistenciaDto>
                {
                    Data = asistenciasDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<AsistenciaDto>>.SuccessResponse(paginatedResponse, "Asistencias obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<AsistenciaDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("{id}")]
        //http://localhost:5225/api/Asistencias/5
        public async Task<ActionResult<ApiResponse<AsistenciaDto>>> Get(int id)
        {
            try
            {
                var asistencia = await _context.Asistencias
                    .Include(a => a.Estudiante)
                    .Include(a => a.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .FirstOrDefaultAsync(a => a.IdAsist == id);

                if (asistencia == null)
                    return NotFound(ApiResponse<AsistenciaDto>.ErrorResponse("Asistencia no encontrada"));

                var asistenciaDto = _mappingService.ToDto(asistencia);
                return Ok(ApiResponse<AsistenciaDto>.SuccessResponse(asistenciaDto, "Asistencia obtenida exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AsistenciaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPost]
        // http://localhost:5225/api/Asistencias
        public async Task<ActionResult<ApiResponse<AsistenciaDto>>> Post(AsistenciaCreateDto asistenciaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<AsistenciaDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                // Verificar permisos para registrar asistencias en esta clase
                if (!await _authService.PuedeRegistrarAsistencias(User, asistenciaDto.IdClase))
                {
                    return StatusCode(403, ApiResponse<AsistenciaDto>.ErrorResponse("No tiene permisos para registrar asistencias en esta clase"));
                }

                var asistencia = _mappingService.ToEntity(asistenciaDto);
                _context.Asistencias.Add(asistencia);
                await _context.SaveChangesAsync();

                // Recargar con relaciones
                await _context.Entry(asistencia)
                    .Reference(a => a.Estudiante)
                    .LoadAsync();
                await _context.Entry(asistencia)
                    .Reference(a => a.Clase)
                    .LoadAsync();

                var responseDto = _mappingService.ToDto(asistencia);
                return CreatedAtAction(nameof(Get), new { id = asistencia.IdAsist }, 
                    ApiResponse<AsistenciaDto>.SuccessResponse(responseDto, "Asistencia registrada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AsistenciaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPut("{id}")]
        //http://localhost:5225/api/Asistencias/5
        public async Task<ActionResult<ApiResponse<AsistenciaDto>>> Put(int id, AsistenciaUpdateDto asistenciaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<AsistenciaDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var asistencia = await _context.Asistencias
                    .Include(a => a.Estudiante)
                    .Include(a => a.Clase)
                    .FirstOrDefaultAsync(a => a.IdAsist == id);

                if (asistencia == null)
                    return NotFound(ApiResponse<AsistenciaDto>.ErrorResponse("Asistencia no encontrada"));

                // Verificar permisos para modificar asistencias en esta clase
                if (!await _authService.PuedeRegistrarAsistencias(User, asistencia.IdClase))
                {
                    return StatusCode(403, ApiResponse<AsistenciaDto>.ErrorResponse("No tiene permisos para modificar asistencias en esta clase"));
                }

                _mappingService.UpdateEntity(asistencia, asistenciaDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(asistencia);
                return Ok(ApiResponse<AsistenciaDto>.SuccessResponse(responseDto, "Asistencia actualizada exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Asistencias.Any(e => e.IdAsist == id))
                    return NotFound(ApiResponse<AsistenciaDto>.ErrorResponse("Asistencia no encontrada"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<AsistenciaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpDelete("{id}")]
        //http://localhost:5225/api/Asistencias/5
        public async Task<ActionResult<ApiResponse<object?>>> Delete(int id)
        {
            try
            {
                var asistencia = await _context.Asistencias
                    .Include(a => a.Clase)
                    .FirstOrDefaultAsync(a => a.IdAsist == id);
                    
                if (asistencia == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Asistencia no encontrada"));

                // Solo administradores pueden eliminar asistencias
                if (!await _authService.EsAdministrador(User))
                {
                    return StatusCode(403, ApiResponse<object>.ErrorResponse("Solo los administradores pueden eliminar asistencias"));
                }

                _context.Asistencias.Remove(asistencia);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Asistencia eliminada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("clase/{claseId}")]
        //http://localhost:5225/api/Asistencias/clase/1
        public async Task<ActionResult<ApiResponse<IEnumerable<AsistenciaDto>>>> GetAsistenciasByClase(int claseId, [FromQuery] DateTime? fecha = null)
        {
            try
            {
                // Verificar permisos para ver asistencias de esta clase
                if (!await _authService.PuedeVerAsistencias(User, claseId))
                {
                    return StatusCode(403, ApiResponse<IEnumerable<AsistenciaDto>>.ErrorResponse("No tiene permisos para ver las asistencias de esta clase"));
                }

                var query = _context.Asistencias
                    .Include(a => a.Estudiante)
                    .Include(a => a.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .Where(a => a.IdClase == claseId);

                if (fecha.HasValue)
                {
                    var fechaInicio = DateTime.SpecifyKind(fecha.Value.Date, DateTimeKind.Utc);
                    var fechaFin = DateTime.SpecifyKind(fechaInicio.AddDays(1), DateTimeKind.Utc);
                    query = query.Where(a => a.FechaAsis >= fechaInicio && a.FechaAsis < fechaFin);
                }

                var asistencias = await query.ToListAsync();
                var asistenciasDto = asistencias.Select(a => _mappingService.ToDto(a));

                return Ok(ApiResponse<IEnumerable<AsistenciaDto>>.SuccessResponse(asistenciasDto, "Asistencias de la clase obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<AsistenciaDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("estudiante/{estudianteId}")]
        //http://localhost:5225/api/Asistencias/estudiante/1
        public async Task<ActionResult<ApiResponse<IEnumerable<AsistenciaDto>>>> GetAsistenciasByEstudiante(int estudianteId, [FromQuery] DateTime? fechaInicio = null, [FromQuery] DateTime? fechaFin = null)
        {
            try
            {
                var query = _context.Asistencias
                    .Include(a => a.Estudiante)
                    .Include(a => a.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .Where(a => a.IdAlumno == estudianteId);

                if (fechaInicio.HasValue)
                {
                    var fechaInicioUtc = DateTime.SpecifyKind(fechaInicio.Value, DateTimeKind.Utc);
                    query = query.Where(a => a.FechaAsis >= fechaInicioUtc);
                }

                if (fechaFin.HasValue)
                {
                    var fechaFinUtc = DateTime.SpecifyKind(fechaFin.Value, DateTimeKind.Utc);
                    query = query.Where(a => a.FechaAsis <= fechaFinUtc);
                }

                var asistencias = await query.OrderByDescending(a => a.FechaAsis).ToListAsync();
                var asistenciasDto = asistencias.Select(a => _mappingService.ToDto(a));

                return Ok(ApiResponse<IEnumerable<AsistenciaDto>>.SuccessResponse(asistenciasDto, "Asistencias del estudiante obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<AsistenciaDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }
    }
}
