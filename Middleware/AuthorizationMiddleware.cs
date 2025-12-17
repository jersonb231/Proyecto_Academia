using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using academia.Data;

namespace academia.Middleware
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AcademiaContext dbContext)
        {
            // Solo procesar si el usuario está autenticado
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var tipoPersona = context.User.FindFirst("tipo_persona")?.Value;
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                {
                    // Si es profesor, agregar claims adicionales
                    if (tipoPersona == "profesor")
                    {
                        var profesor = await dbContext.Profesores
                            .FirstOrDefaultAsync(p => p.IdPersona == userId);

                        if (profesor != null)
                        {
                            var identity = context.User.Identity as ClaimsIdentity;
                            if (identity != null)
                            {
                                // Agregar claim con el ID del profesor
                                identity.AddClaim(new Claim("id_profesor", profesor.IdProfesor.ToString()));
                                
                                // Agregar permisos específicos del profesor
                                identity.AddClaim(new Claim("permiso", "ver_mis_clases"));
                                identity.AddClaim(new Claim("permiso", "ver_mis_estudiantes"));
                                identity.AddClaim(new Claim("permiso", "registrar_asistencias"));
                                identity.AddClaim(new Claim("permiso", "ver_mis_asistencias"));
                            }
                        }
                    }
                    // Si es administrador, agregar todos los permisos
                    else if (tipoPersona == "administrador")
                    {
                        var identity = context.User.Identity as ClaimsIdentity;
                        if (identity != null)
                        {
                            identity.AddClaim(new Claim("permiso", "administrador_total"));
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}
