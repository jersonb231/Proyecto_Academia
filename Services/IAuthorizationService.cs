using System.Security.Claims;

namespace academia.Services
{
    public interface IAuthorizationService
    {
        Task<bool> EsAdministrador(ClaimsPrincipal user);
        Task<bool> EsProfesor(ClaimsPrincipal user);
        Task<int?> ObtenerIdProfesor(ClaimsPrincipal user);
        Task<bool> PuedeVerClase(ClaimsPrincipal user, int idClase);
        Task<bool> PuedeModificarClase(ClaimsPrincipal user, int idClase);
        Task<bool> PuedeVerAsistencias(ClaimsPrincipal user, int idClase);
        Task<bool> PuedeRegistrarAsistencias(ClaimsPrincipal user, int idClase);
    }
}
