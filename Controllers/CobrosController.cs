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
    public class CobrosController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IMappingService _mappingService;

        public CobrosController(AcademiaContext context, IMappingService mappingService)
        {
            _context = context;
            _mappingService = mappingService;
        }

        //http://localhost:5225/api/Cobros
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<CobroDto>>>> GetCobros([FromQuery] PaginationParams pagination)
        {
            try
            {
                var totalRecords = await _context.Cobros.CountAsync();
                var cobros = await _context.Cobros
                    .Include(c => c.Estudiante)
                    .Skip(pagination.Skip)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var cobrosDto = cobros.Select(c => _mappingService.ToDto(c));
                var paginatedResponse = new PaginatedResponse<CobroDto>
                {
                    Data = cobrosDto,
                    TotalRecords = totalRecords,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return Ok(ApiResponse<PaginatedResponse<CobroDto>>.SuccessResponse(paginatedResponse, "Cobros obtenidos exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<PaginatedResponse<CobroDto>>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Cobros/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CobroDto>>> GetCobro(int id)
        {
            try
            {
                var cobro = await _context.Cobros
                    .Include(c => c.Estudiante)
                    .FirstOrDefaultAsync(c => c.IdCobro == id);

                if (cobro == null)
                    return NotFound(ApiResponse<CobroDto>.ErrorResponse("Cobro no encontrado"));

                var cobroDto = _mappingService.ToDto(cobro);
                return Ok(ApiResponse<CobroDto>.SuccessResponse(cobroDto, "Cobro obtenido exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CobroDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        //http://localhost:5225/api/Cobros
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CobroDto>>> PostCobro(CobroCreateDto cobroDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<CobroDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var cobro = _mappingService.ToEntity(cobroDto);
                _context.Cobros.Add(cobro);
                await _context.SaveChangesAsync();

                // Recargar con relaciones
                await _context.Entry(cobro)
                    .Reference(c => c.Estudiante)
                    .LoadAsync();

                var responseDto = _mappingService.ToDto(cobro);
                return CreatedAtAction(nameof(GetCobro), new { id = cobro.IdCobro }, 
                    ApiResponse<CobroDto>.SuccessResponse(responseDto, "Cobro registrado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CobroDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        //http://localhost:5225/api/Cobros/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<CobroDto>>> PutCobro(int id, CobroUpdateDto cobroDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<CobroDto>.ErrorResponse("Datos de entrada inválidos", ModelState));

            try
            {
                var cobro = await _context.Cobros
                    .Include(c => c.Estudiante)
                    .FirstOrDefaultAsync(c => c.IdCobro == id);

                if (cobro == null)
                    return NotFound(ApiResponse<CobroDto>.ErrorResponse("Cobro no encontrado"));

                _mappingService.UpdateEntity(cobro, cobroDto);
                await _context.SaveChangesAsync();

                var responseDto = _mappingService.ToDto(cobro);
                return Ok(ApiResponse<CobroDto>.SuccessResponse(responseDto, "Cobro actualizado exitosamente"));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CobroExists(id))
                    return NotFound(ApiResponse<CobroDto>.ErrorResponse("Cobro no encontrado"));
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<CobroDto>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        // http://localhost:5225/api/Cobros/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object?>>> DeleteCobro(int id)
        {
            try
            {
                var cobro = await _context.Cobros.FindAsync(id);
                if (cobro == null)
                    return NotFound(ApiResponse<object>.ErrorResponse("Cobro no encontrado"));

                _context.Cobros.Remove(cobro);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object?>.SuccessResponse(null, "Cobro eliminado exitosamente"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Error interno del servidor", ex.Message));
            }
        }

        private bool CobroExists(int id)
        {
            return _context.Cobros.Any(e => e.IdCobro == id);
        }
    }
}
