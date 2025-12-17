using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using academia.Data;

namespace academia.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly AcademiaContext _context;

        public AuthorizationService(AcademiaContext context)
        {
            _context = context;
        }

        public Task<bool> EsAdministrador(ClaimsPrincipal user)
        {
            var tipoPersona = user.FindFirst("tipo_persona")?.Value;
            return Task.FromResult(tipoPersona == "administrador");
        }

        public Task<bool> EsProfesor(ClaimsPrincipal user)
        {
            var tipoPersona = user.FindFirst("tipo_persona")?.Value;
            return Task.FromResult(tipoPersona == "profesor");
        }

        public Task<int?> ObtenerIdProfesor(ClaimsPrincipal user)
        {
            // Primero intentar obtener el id_profesor directamente del token
            var idProfesorClaim = user.FindFirst("id_profesor")?.Value;
            if (!string.IsNullOrEmpty(idProfesorClaim) && int.TryParse(idProfesorClaim, out int idProfesor))
            {
                return Task.FromResult<int?>(idProfesor);
            }

            // Si no está en el token, buscar en la base de datos (fallback)
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Task.FromResult<int?>(null);

            var profesor = _context.Profesores
                .FirstOrDefault(p => p.IdPersona == userId);

            return Task.FromResult<int?>(profesor?.IdProfesor);
        }

        public async Task<bool> PuedeVerClase(ClaimsPrincipal user, int idClase)
        {
            // Los administradores pueden ver todas las clases
            if (await EsAdministrador(user))
                return true;

            // Los profesores solo pueden ver sus propias clases
            if (await EsProfesor(user))
            {
                var idProfesor = await ObtenerIdProfesor(user);
                if (idProfesor == null)
                    return false;

                var clase = await _context.Clases.FindAsync(idClase);
                return clase != null && clase.IdProfesor == idProfesor;
            }

            return false;
        }

        public async Task<bool> PuedeModificarClase(ClaimsPrincipal user, int idClase)
        {
            // Solo los administradores pueden modificar clases
            return await EsAdministrador(user);
        }

        public async Task<bool> PuedeVerAsistencias(ClaimsPrincipal user, int idClase)
        {
            // Los administradores pueden ver todas las asistencias
            if (await EsAdministrador(user))
                return true;

            // Los profesores pueden ver asistencias de sus clases
            if (await EsProfesor(user))
            {
                var idProfesor = await ObtenerIdProfesor(user);
                if (idProfesor == null)
                    return false;

                var clase = await _context.Clases.FindAsync(idClase);
                return clase != null && clase.IdProfesor == idProfesor;
            }

            return false;
        }

        public async Task<bool> PuedeRegistrarAsistencias(ClaimsPrincipal user, int idClase)
        {
            // Los administradores pueden registrar asistencias en cualquier clase
            if (await EsAdministrador(user))
                return true;

            // Los profesores pueden registrar asistencias en sus propias clases
            if (await EsProfesor(user))
            {
                var idProfesor = await ObtenerIdProfesor(user);
                if (idProfesor == null)
                    return false;

                var clase = await _context.Clases.FindAsync(idClase);
                return clase != null && clase.IdProfesor == idProfesor;
            }

            return false;
        }
    }
}
