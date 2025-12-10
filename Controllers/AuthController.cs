using ClinicaBackend.Data;
using ClinicaBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ClinicaDbContext _context;

        public AuthController(ClinicaDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Usuario) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "El usuario y la contraseña son obligatorios." });
            }

            // En este ejemplo, el "usuario" es el DNI (Documento)
            var paciente = await _context.Pacientes
                .FirstOrDefaultAsync(p => p.Documento == request.Usuario);

            if (paciente == null || paciente.Password != request.Password)
            {
                return Unauthorized(new { message = "Credenciales inválidas." });
            }

            return Ok(new
            {
                id = paciente.Id,
                documento = paciente.Documento,
                nombres = paciente.Nombres,
                apellidos = paciente.Apellidos,
                correo = paciente.Correo,
                rol = "Paciente"
            });
        }
    }
}
