using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using academia.Data;
using academia.Models;
using academia.DTOs;
using academia.Services;

namespace academia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EstudiantesController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;

        public EstudiantesController(AcademiaContext context, IMappingService mappingService)
        {
            _context = context;
            _mappingService = mappingService;
        }

        // GET: api/Estudiantes
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<EstudianteDto>>>> GetEstudiantes([FromQuery] PaginationParams pagination)
        {
            try
            {
                var totalRecords = await _context.Estudiantes.CountAsync();
                
                var estudiantes = await _context.Estudiantes
                    .Include(e => e.Representantes)
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var estudiantesDto = estudiantes.Select(e => _mappingService.ToDto(e));

                var paginatedResponse = new PaginatedResponse<EstudianteDto>
                {
                    Data = estudiantesDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<EstudianteDto>>.SuccessResponse(paginatedResponse, "Estudiantes obtenidos exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<EstudianteDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Estudiantes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EstudianteDto>>> GetEstudiante(int id)
        {
            try
            {
                var estudiante = await _context.Estudiantes
                    .Include(e => e.Representantes)
                    .FirstOrDefaultAsync(e => e.IdAlumno == id);

                if (estudiante == null)
                    return NotFound(ApiResponse<EstudianteDto>.ErrorResponse("Estudiante no encontrado"));

                var estudianteDto = _mappingService.ToDto(estudiante);
                return Ok(ApiResponse<EstudianteDto>.SuccessResponse(estudianteDto, "Estudiante obtenido exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<EstudianteDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // POST: api/Estudiantes
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EstudianteDto>>> PostEstudiante(EstudianteCreateDto estudianteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<EstudianteDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var estudiante = _mappingService.ToEntity(estudianteDto);
                _context.Estudiantes.Add(estudiante);
                await _context.SaveChangesAsync();

                // Recargar con los representantes incluidos
                await _context.Entry(estudiante)
                    .Collection(e => e.Representantes)
                    .LoadAsync();

                var responseDto = _mappingService.ToDto(estudiante);
                return CreatedAtAction(nameof(GetEstudiante), new { id = estudiante.IdAlumno }, 
                    ApiResponse<EstudianteDto>.SuccessResponse(responseDto, "Estudiante creado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<EstudianteDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // PUT: api/Estudiantes/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EstudianteDto>>> PutEstudiante(int id, EstudianteUpdateDto estudianteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<EstudianteDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var estudiante = await _context.Estudiantes
                    .Include(e => e.Representantes)
                    .FirstOrDefaultAsync(e => e.IdAlumno == id);

                if (estudiante == null)
                    return NotFound(ApiResponse<EstudianteDto>.ErrorResponse("Estudiante no encontrado"));

                _mappingService.UpdateEntity(estudiante, estudianteDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(estudiante);
                return Ok(ApiResponse<EstudianteDto>.SuccessResponse(responseDto, "Estudiante actualizado exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstudianteExists(id))
                    return NotFound(ApiResponse<EstudianteDto>.ErrorResponse("Estudiante no encontrado"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<EstudianteDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // DELETE: api/Estudiantes/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object?>>> DeleteEstudiante(int id)
        {
            try
            {
                var estudiante = await _context.Estudiantes.FindAsync(id);
                if (estudiante == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Estudiante no encontrado"));

                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Estudiante eliminado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // GET: api/Estudiantes/clase/{claseId}
        [HttpGet("clase/{claseId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<EstudianteDto>>>> GetEstudiantesByClase(int claseId)
        {
            try
            {
                var estudiantes = await _context.Inscripciones
                    .Where(i => i.IdClase == claseId)
                    .Include(i => i.Estudiante)
                        .ThenInclude(e => e.Representantes)
                    .Select(i => i.Estudiante)
                    .ToListAsync();

                var estudiantesDto = estudiantes.Select(e => _mappingService.ToDto(e));
                return Ok(ApiResponse<IEnumerable<EstudianteDto>>.SuccessResponse(estudiantesDto, "Estudiantes de la clase obtenidos exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<EstudianteDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.IdAlumno == id);
        }
    }
}
