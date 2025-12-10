using ClinicaBackend.Data;
using ClinicaBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly ClinicaDbContext _context;

        public PacientesController(ClinicaDbContext context)
        {
            _context = context;
        }

        // GET: api/pacientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paciente>>> GetPacientes()
        {
            return await _context.Pacientes.ToListAsync();
        }

        // GET: api/pacientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Paciente>> GetPaciente(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);

            if (paciente == null)
                return NotFound();

            return paciente;
        }

        // POST: api/pacientes
        // (CRUD genérico, lo dejamos por si lo usas desde Swagger)
        [HttpPost]
        public async Task<ActionResult<Paciente>> PostPaciente(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPaciente), new { id = paciente.Id }, paciente);
        }

        // PUT: api/pacientes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPaciente(int id, Paciente paciente)
        {
            if (id != paciente.Id)
                return BadRequest("El id de la URL no coincide con el cuerpo.");

            _context.Entry(paciente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Pacientes.AnyAsync(p => p.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/pacientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null)
                return NotFound();

            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 🔹 REGISTRO desde el frontend
        // POST: api/pacientes/registrar
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarPacienteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Documento) ||
                string.IsNullOrWhiteSpace(request.Nombres) ||
                string.IsNullOrWhiteSpace(request.Apellidos) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Documento, nombres, apellidos y contraseña son obligatorios." });
            }

            // Validar que no se repita el documento
            var yaExiste = await _context.Pacientes
                .AnyAsync(p => p.Documento == request.Documento);

            if (yaExiste)
            {
                return BadRequest(new { message = "Ya existe un paciente registrado con este documento." });
            }

            var paciente = new Paciente
            {
                Documento = request.Documento,
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Telefono = request.Telefono,
                Correo = request.Correo,
                Password = request.Password,
                // Como aún no pides fecha de nacimiento en el frontend, ponemos una por defecto.
                FechaNacimiento = DateTime.Today
            };

            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Paciente registrado correctamente.",
                paciente = new
                {
                    id = paciente.Id,
                    paciente.Documento,
                    paciente.Nombres,
                    paciente.Apellidos,
                    paciente.Correo
                }
            });
        }
    }
}
