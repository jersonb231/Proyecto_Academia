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
    public class ProfesoresController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;
        private readonly IPasswordService _passwordService;

        public ProfesoresController(AcademiaContext context, IMappingService mappingService, IPasswordService passwordService)
        {
            _context = context;
            _mappingService = mappingService;
            _passwordService = passwordService;
        }

        [HttpGet]
        //http://localhost:5225/api/Profesores
        public async Task<ActionResult<ApiResponse<PaginatedResponse<ProfesorDto>>>> Get([FromQuery] PaginationParams pagination)
        {
            try
            {
                var totalRecords = await _context.Profesores.CountAsync();
                var profesores = await _context.Profesores
                    .Include(p => p.Persona)
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var profesoresDto = profesores.Select(p => _mappingService.ToDto(p));
                var paginatedResponse = new PaginatedResponse<ProfesorDto>
                {
                    Data = profesoresDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<ProfesorDto>>.SuccessResponse(paginatedResponse));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<ProfesorDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("{id}")]
        //http://localhost:5225/api/Profesores/5
        public async Task<ActionResult<ApiResponse<ProfesorDto>>> Get(int id)
        {
            try
            {
                var profesor = await _context.Profesores
                    .Include(p => p.Persona)
                    .FirstOrDefaultAsync(p => p.IdProfesor == id);

                if (profesor == null)
                    return NotFound(ApiResponse<ProfesorDto>.ErrorResponse("Profesor no encontrado"));

                var profesorDto = _mappingService.ToDto(profesor);
                return Ok(ApiResponse<ProfesorDto>.SuccessResponse(profesorDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProfesorDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("persona/{idPersona}")]
        //http://localhost:5225/api/Profesores/persona/5
        public async Task<ActionResult<ApiResponse<ProfesorDto>>> GetByPersona(int idPersona)
        {
            try
            {
                var profesor = await _context.Profesores
                    .Include(p => p.Persona)
                    .FirstOrDefaultAsync(p => p.IdPersona == idPersona);

                if (profesor == null)
                    return NotFound(ApiResponse<ProfesorDto>.ErrorResponse("Profesor no encontrado para esta persona"));

                var profesorDto = _mappingService.ToDto(profesor);
                return Ok(ApiResponse<ProfesorDto>.SuccessResponse(profesorDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProfesorDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPost]
        //http://localhost:5225/api/Profesores
        public async Task<ActionResult<ApiResponse<ProfesorDto>>> Post(ProfesorCreateDto profesorDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ProfesorDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var profesor = _mappingService.ToEntity(profesorDto);
                
                // Hashear la contraseña si se proporcionó
                if (!string.IsNullOrEmpty(profesorDto.Contraseña))
                {
                    profesor.Contraseña = _passwordService.HashPassword(profesorDto.Contraseña);
                }
                
                _context.Profesores.Add(profesor);
                await _context.SaveChangesAsync();

                await _context.Entry(profesor).Reference(p => p.Persona).LoadAsync();
                var responseDto = _mappingService.ToDto(profesor);

                return CreatedAtAction(nameof(Get), new { id = profesor.IdProfesor }, 
                    ApiResponse<ProfesorDto>.SuccessResponse(responseDto, "Profesor creado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProfesorDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPut("{id}")]
        //http://localhost:5225/api/Profesores/5
        public async Task<ActionResult<ApiResponse<ProfesorDto>>> Put(int id, ProfesorUpdateDto profesorDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<ProfesorDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var profesor = await _context.Profesores
                    .Include(p => p.Persona)
                    .FirstOrDefaultAsync(p => p.IdProfesor == id);

                if (profesor == null)
                    return NotFound(ApiResponse<ProfesorDto>.ErrorResponse("Profesor no encontrado"));

                _mappingService.UpdateEntity(profesor, profesorDto);
                
                // Hashear la contraseña si se proporcionó
                if (!string.IsNullOrEmpty(profesorDto.Contraseña))
                {
                    profesor.Contraseña = _passwordService.HashPassword(profesorDto.Contraseña);
                }
                
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(profesor);
                return Ok(ApiResponse<ProfesorDto>.SuccessResponse(responseDto, "Profesor actualizado exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Profesores.Any(e => e.IdProfesor == id))
                    return NotFound(ApiResponse<ProfesorDto>.ErrorResponse("Profesor no encontrado"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<ProfesorDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpDelete("{id}")]
        //http://localhost:5225/api/Profesores/5
        public async Task<ActionResult<ApiResponse<object?>>> Delete(int id)
        {
            try
            {
                var profesor = await _context.Profesores.FindAsync(id);
                if (profesor == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Profesor no encontrado"));

                _context.Profesores.Remove(profesor);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Profesor eliminado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }
    }
}
