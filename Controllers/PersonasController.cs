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
    public class PersonasController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;
        private readonly IPasswordService _passwordService;

        public PersonasController(AcademiaContext context, IMappingService mappingService, IPasswordService passwordService)
        {
            _context = context;
            _mappingService = mappingService;
            _passwordService = passwordService;
        }

        [HttpGet]
        //http://localhost:5225/api/Personas
        public async Task<ActionResult<ApiResponse<PaginatedResponse<PersonaDto>>>> GetPersonas([FromQuery] PaginationParams pagination)
        {
            try
            {
                var totalRecords = await _context.Personas.CountAsync();
                
                var personas = await _context.Personas
                    .Include(p => p.Profesores)
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var personasDto = personas.Select(p => _mappingService.ToDto(p));

                var paginatedResponse = new PaginatedResponse<PersonaDto>
                {
                    Data = personasDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<PersonaDto>>.SuccessResponse(paginatedResponse, "Personas obtenidas exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<PersonaDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpGet("{id}")]
        //http://localhost:5225/api/Personas/5
        public async Task<ActionResult<ApiResponse<PersonaDto>>> GetPersona(int id)
        {
            try
            {
                var persona = await _context.Personas
                    .Include(p => p.Profesores)
                    .FirstOrDefaultAsync(p => p.IdPersona == id);

                if (persona == null)
                    return NotFound(ApiResponse<PersonaDto>.ErrorResponse("Persona no encontrada"));

                var personaDto = _mappingService.ToDto(persona);
                return Ok(ApiResponse<PersonaDto>.SuccessResponse(personaDto, "Persona obtenida exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PersonaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPost]
        //http://localhost:5225/api/Personas
        public async Task<ActionResult<ApiResponse<PersonaDto>>> PostPersona(PersonaCreateDto personaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PersonaDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            // Verificar si el email ya existe
            if (await _context.Personas.AnyAsync(p => p.Correo == personaDto.Correo))
                return BadRequest(ApiResponse<PersonaDto>.ErrorResponse("El correo electrónico ya está registrado"));

            try
            {
                var persona = _mappingService.ToEntity(personaDto);
                persona.Contraseña = _passwordService.HashPassword(persona.Contraseña);

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(persona);
                return CreatedAtAction(nameof(GetPersona), new { id = persona.IdPersona }, 
                    ApiResponse<PersonaDto>.SuccessResponse(responseDto, "Persona creada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PersonaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpPut("{id}")]
        //http://localhost:5225/api/Personas/5
        public async Task<ActionResult<ApiResponse<PersonaDto>>> PutPersona(int id, PersonaUpdateDto personaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<PersonaDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var persona = await _context.Personas.FindAsync(id);
                if (persona == null)
                    return NotFound(ApiResponse<PersonaDto>.ErrorResponse("Persona no encontrada"));

                _mappingService.UpdateEntity(persona, personaDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(persona);
                return Ok(ApiResponse<PersonaDto>.SuccessResponse(responseDto, "Persona actualizada exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Personas.AnyAsync(p => p.IdPersona == id))
                    return NotFound(ApiResponse<PersonaDto>.ErrorResponse("Persona no encontrada"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PersonaDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        [HttpDelete("{id}")]
        //http://localhost:5225/api/Personas/5
        public async Task<ActionResult<ApiResponse<object?>>> DeletePersona(int id)
        {
            try
            {
                var persona = await _context.Personas.FindAsync(id);
                if (persona == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Persona no encontrada"));

                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Persona eliminada exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }
    }
}
