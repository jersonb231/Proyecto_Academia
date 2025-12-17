using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using academia.Data;
using academia.Models;
using academia.Services;

namespace academia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AcademiaContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordService _passwordService;

        public AuthController(AcademiaContext context, IConfiguration config, IPasswordService passwordService)
        {
            _context = context;
            _config = config;
            _passwordService = passwordService;
        }

        [HttpPost("login")]
        //http://localhost:5225/api/Auth/login
        public IActionResult Login([FromBody] LoginRequest login)
        {
            try
            {
                // Validar ModelState
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Datos de entrada inválidos", errors = ModelState });

                // Primero buscar en Personas (administradores y profesores con acceso al sistema)
                var user = _context.Personas.FirstOrDefault(x => x.Correo == login.Email);
                
                if (user != null)
                {
                    // Verificar contraseña con hash
                    if (!_passwordService.VerifyPassword(login.Password, user.Contraseña))
                        return Unauthorized(new { message = "Credenciales inválidas." });

                    // Chequeo de correo nulo o vacío para evitar advertencias y posibles errores
                    if (string.IsNullOrEmpty(user.Correo))
                        return BadRequest(new { message = "Usuario sin correo válido" });
                         
                    var token = GenerateJwtToken(user);

                    // Si es profesor, buscar el idProfesor correspondiente
                    int? idProfesor = null;
                    if (user.TipoPersona == "profesor")
                    {
                        var profesorData = _context.Profesores.FirstOrDefault(p => p.IdPersona == user.IdPersona);
                        idProfesor = profesorData?.IdProfesor;
                    }

                    return Ok(new
                    {
                        token,
                        nombre = user.Nombre,
                        apellido = user.Apellido,
                        email = user.Correo,
                        tipoPersona = user.TipoPersona,
                        esProfesor = user.TipoPersona == "profesor",
                        idPersona = user.IdPersona,
                        idProfesor = idProfesor
                    });
                }

                // Si no se encuentra en Personas, buscar en Profesores
                var profesor = _context.Profesores.FirstOrDefault(x => x.Correo == login.Email);
                
                if (profesor == null)
                    return Unauthorized(new { message = "Credenciales inválidas." });

                // Verificar si el profesor tiene contraseña configurada
                if (string.IsNullOrEmpty(profesor.Contraseña))
                    return Unauthorized(new { message = "Profesor sin contraseña configurada. Contacte al administrador." });

                // Verificar contraseña con hash
                if (!_passwordService.VerifyPassword(login.Password, profesor.Contraseña))
                    return Unauthorized(new { message = "Credenciales inválidas." });

                // Usar el IdPersona real si existe, sino usar un ID único basado en el IdProfesor
                var idPersonaParaToken = profesor.IdPersona ?? profesor.IdProfesor;
                
                var profesorAsPersona = new Persona
                {
                    IdPersona = idPersonaParaToken,
                    Nombre = profesor.Nombre,
                    Apellido = profesor.Apellido,
                    Correo = profesor.Correo,
                    TipoPersona = "profesor"
                };

                var profesorToken = GenerateJwtToken(profesorAsPersona, profesor.IdProfesor);

                return Ok(new
                {
                    token = profesorToken,
                    nombre = profesor.Nombre,
                    apellido = profesor.Apellido,
                    email = profesor.Correo,
                    tipoPersona = "profesor",
                    esProfesor = true,
                    idProfesor = profesor.IdProfesor,
                    idPersona = idPersonaParaToken // Siempre incluir un idPersona válido
                });
            }
            catch (Exception ex)
            {
                // Log del error para debugging
                Console.WriteLine($"Error en login: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                
                return StatusCode(500, new { 
                    message = "Error interno del servidor al procesar el login",
                    error = ex.Message 
                });
            }
        }

        private string GenerateJwtToken(Persona user, int? idProfesor = null)
        {
            // Obtener la clave JWT desde variables de entorno o configuración
            var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
                           ?? _config["Jwt:SecretKey"];
            
            if (string.IsNullOrEmpty(secretKey))
                throw new Exception("Falta JWT_SECRET_KEY en variables de entorno o configuración");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Claims básicos
            var claimsList = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Correo!),
                new Claim(ClaimTypes.NameIdentifier, user.IdPersona.ToString()),
                new Claim("nombre_completo", $"{user.Nombre} {user.Apellido}"),
                new Claim("tipo_persona", user.TipoPersona ?? "usuario"),
                new Claim("email", user.Correo!),
                new Claim(JwtRegisteredClaimNames.Sub, user.IdPersona.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, 
                    new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), 
                    ClaimValueTypes.Integer64)
            };

            // Si es profesor, agregar el idProfesor al token
            if (user.TipoPersona == "profesor")
            {
                // Si se pasó idProfesor como parámetro, usarlo directamente
                if (idProfesor.HasValue)
                {
                    claimsList.Add(new Claim("id_profesor", idProfesor.Value.ToString()));
                }
                else
                {
                    // Si no, buscar en la base de datos
                    var profesor = _context.Profesores.FirstOrDefault(p => p.IdPersona == user.IdPersona);
                    if (profesor != null)
                    {
                        claimsList.Add(new Claim("id_profesor", profesor.IdProfesor.ToString()));
                    }
                }
            }

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claimsList,
                expires: DateTime.UtcNow.AddDays(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("generate-hash")]
        //http://localhost:5225/api/Auth/generate-hash
        public IActionResult GenerateHash([FromBody] GenerateHashRequest request)
        {
            string newHash = _passwordService.HashPassword(request.Password);
            
            return Ok(new { 
                password = request.Password,
                newHash = newHash,
                verification = _passwordService.VerifyPassword(request.Password, newHash)
            });
        }

        public class GenerateHashRequest
        {
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("debug-login")]
        //http://localhost:5225/api/Auth/debug-login
        public IActionResult DebugLogin([FromBody] LoginRequest login)
        {
            // Buscar usuario por email
            var user = _context.Personas.FirstOrDefault(x => x.Correo == login.Email);

            if (user == null)
                return Ok(new { 
                    message = "Usuario no encontrado", 
                    email = login.Email,
                    totalUsers = _context.Personas.Count(),
                    allEmails = _context.Personas.Select(p => p.Correo).ToList()
                });

            // Verificar contraseña con hash
            bool passwordMatch = _passwordService.VerifyPassword(login.Password, user.Contraseña);
            
            return Ok(new { 
                message = "Debug info",
                email = login.Email,
                userFound = true,
                userName = user.Nombre,
                userLastName = user.Apellido,
                storedHash = user.Contraseña,
                passwordProvided = login.Password,
                passwordMatch = passwordMatch,
                hashLength = user.Contraseña?.Length ?? 0
            });
        }

        [HttpPost("register")]
        //http://localhost:5225/api/Auth/register
        public async Task<IActionResult> Register([FromBody] Persona persona)
        {
            // Validar ModelState
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Datos de entrada inválidos", errors = ModelState });

            // Verificar si el email ya existe
            if (_context.Personas.Any(p => p.Correo == persona.Correo))
                return BadRequest(new { message = "El correo electrónico ya está registrado" });

            // Hash de la contraseña
            persona.Contraseña = _passwordService.HashPassword(persona.Contraseña);

            try
            {
                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Usuario registrado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}