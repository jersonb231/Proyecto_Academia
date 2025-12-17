using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using academia.Data;
using academia.Models;
using academia.DTOs;
using academia.Services;
using System.Security.Claims;

namespace academia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InscripcionesController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;

        public InscripcionesController(AcademiaContext context, IMappingService mappingService)
        {
            _context = context;
            _mappingService = mappingService;
        }

        private bool IsAdministrator()
        {
            var tipoPersona = User.FindFirst("tipo_persona")?.Value;
            return tipoPersona == "administrador";
        }

        //http://localhost:5225/api/Inscripciones
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<InscripcionDto>>>> GetInscripciones([FromQuery] PaginationParams pagination)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            try
            {
                var totalRecords = await _context.Inscripciones.CountAsync();
                var inscripciones = await _context.Inscripciones
                    .Include(i => i.Estudiante)
                    .Include(i => i.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var inscripcionesDto = inscripciones.Select(i => _mappingService.ToDto(i));
                var paginatedResponse = new PaginatedResponse<InscripcionDto>
                {
                    Data = inscripcionesDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<InscripcionDto>>.SuccessResponse(paginatedResponse, "Inscripciones obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<InscripcionDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Inscripciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<InscripcionDto>>> GetInscripcion(int id)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            try
            {
                var inscripcion = await _context.Inscripciones
                    .Include(i => i.Estudiante)
                    .Include(i => i.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .FirstOrDefaultAsync(i => i.IdInsc == id);

                if (inscripcion == null)
                    return NotFound(ApiResponse<InscripcionDto>.ErrorResponse("Inscripción no encontrada"));

                var inscripcionDto = _mappingService.ToDto(inscripcion);
                return Ok(ApiResponse<InscripcionDto>.SuccessResponse(inscripcionDto, "Inscripción obtenida exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<InscripcionDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Inscripciones
        [HttpPost]
        public async Task<ActionResult<ApiResponse<InscripcionDto>>> PostInscripcion(InscripcionCreateDto inscripcionDto)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<InscripcionDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var inscripcion = _mappingService.ToEntity(inscripcionDto);
                _context.Inscripciones.Add(inscripcion);
                await _context.SaveChangesAsync();

                // Recargar con relaciones
                await _context.Entry(inscripcion)
                    .Reference(i => i.Estudiante)
                    .LoadAsync();
                await _context.Entry(inscripcion)
                    .Reference(i => i.Clase)
                    .LoadAsync();

                var responseDto = _mappingService.ToDto(inscripcion);
                return CreatedAtAction(nameof(GetInscripcion), new { id = inscripcion.IdInsc }, 
                    ApiResponse<InscripcionDto>.SuccessResponse(responseDto, "Inscripción creada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<InscripcionDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Inscripciones/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<InscripcionDto>>> PutInscripcion(int id, InscripcionUpdateDto inscripcionDto)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<InscripcionDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var inscripcion = await _context.Inscripciones
                    .Include(i => i.Estudiante)
                    .Include(i => i.Clase)
                    .FirstOrDefaultAsync(i => i.IdInsc == id);

                if (inscripcion == null)
                    return NotFound(ApiResponse<InscripcionDto>.ErrorResponse("Inscripción no encontrada"));

                _mappingService.UpdateEntity(inscripcion, inscripcionDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(inscripcion);
                return Ok(ApiResponse<InscripcionDto>.SuccessResponse(responseDto, "Inscripción actualizada exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InscripcionExists(id))
                    return NotFound(ApiResponse<InscripcionDto>.ErrorResponse("Inscripción no encontrada"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<InscripcionDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Inscripciones/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object?>>> DeleteInscripcion(int id)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            try
            {
                var inscripcion = await _context.Inscripciones.FindAsync(id);
                if (inscripcion == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Inscripción no encontrada"));

                _context.Inscripciones.Remove(inscripcion);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Inscripción eliminada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Inscripciones/clase/{claseId}
        [HttpGet("clase/{claseId}")]
        //http://localhost:5225/api/Inscripciones/clase/1
        public async Task<ActionResult<ApiResponse<IEnumerable<InscripcionDto>>>> GetInscripcionesByClase(int claseId)
        {
            if (!IsAdministrator())
            {
                return Forbid("Acceso denegado. Solo los administradores pueden acceder a las inscripciones.");
            }

            try
            {
                var inscripciones = await _context.Inscripciones
                    .Include(i => i.Estudiante)
                    .Include(i => i.Clase)
                        .ThenInclude(c => c!.EstiloDanza)
                    .Where(i => i.IdClase == claseId && i.Estado.ToLower() == "activa")
                    .ToListAsync();

                var inscripcionesDto = inscripciones.Select(i => _mappingService.ToDto(i));
                return Ok(ApiResponse<IEnumerable<InscripcionDto>>.SuccessResponse(inscripcionesDto, "Inscripciones de la clase obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<InscripcionDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        private bool InscripcionExists(int id)
        {
            return _context.Inscripciones.Any(e => e.IdInsc == id);
        }
    }
}
