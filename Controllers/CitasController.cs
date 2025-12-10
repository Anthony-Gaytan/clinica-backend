using ClinicaBackend.Data;
using ClinicaBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaBackend.Controllers
{
    // 🔹 DTO para reservar citas
    public class ReservarCitaDto
    {
        public string Especialidad { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;  // "2025-12-10"
        public string Hora { get; set; } = string.Empty;   // "16:30"
        public string Motivo { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ClinicaDbContext _context;

        public CitasController(ClinicaDbContext context)
        {
            _context = context;
        }

        // GET: api/citas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cita>>> GetCitas()
        {
            return await _context.Citas
                .Include(c => c.Paciente)
                .ToListAsync();
        }

        // GET: api/citas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cita>> GetCita(int id)
        {
            var cita = await _context.Citas
                .Include(c => c.Paciente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cita == null)
                return NotFound();

            return cita;
        }

        // GET: api/citas/por-paciente/3
        [HttpGet("por-paciente/{pacienteId}")]
        public async Task<ActionResult<IEnumerable<Cita>>> GetCitasPorPaciente(int pacienteId)
        {
            return await _context.Citas
                .Include(c => c.Paciente)
                .Where(c => c.PacienteId == pacienteId)
                .ToListAsync();
        }

        // POST: api/citas
        [HttpPost]
        public async Task<ActionResult<Cita>> PostCita(Cita cita)
        {
            var pacienteExiste = await _context.Pacientes.AnyAsync(p => p.Id == cita.PacienteId);
            if (!pacienteExiste)
                return BadRequest($"No existe un paciente con Id = {cita.PacienteId}");

            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCita), new { id = cita.Id }, cita);
        }

        // PUT: api/citas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCita(int id, Cita cita)
        {
            if (id != cita.Id)
                return BadRequest("El id de la URL no coincide con el cuerpo.");

            _context.Entry(cita).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Citas.AnyAsync(c => c.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/citas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCita(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
                return NotFound();

            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/citas/especialidades
        [HttpGet("especialidades")]
        public ActionResult<IEnumerable<object>> GetEspecialidades()
        {
            var lista = new[]
            {
                new { id = 1, nombre = "Odontología general" },
                new { id = 2, nombre = "Ortodoncia" },
                new { id = 3, nombre = "Endodoncia" },
                new { id = 4, nombre = "Rehabilitación oral" }
            };

            return Ok(lista);
        }

        // ⬇⬇⬇ AGREGAR DESDE AQUÍ EL NUEVO ENDPOINT PARA RESERVAR CITA ⬇⬇⬇

        // POST: api/citas/reservar
        [HttpPost("reservar")]
        public async Task<ActionResult> ReservarCita([FromBody] ReservarCitaRequest request)
        {
            if (request.PacienteId <= 0)
                return BadRequest("PacienteId es obligatorio.");

            var pacienteExiste = await _context.Pacientes
                .AnyAsync(p => p.Id == request.PacienteId);

            if (!pacienteExiste)
                return BadRequest($"No existe un paciente con Id = {request.PacienteId}");

            DateTime fechaHora;
            if (!DateTime.TryParse($"{request.Fecha} {request.Hora}", out fechaHora))
            {
                return BadRequest("Fecha u hora inválidas.");
            }

            var nuevaCita = new Cita
            {
                PacienteId = request.PacienteId,
                FechaHora = fechaHora,
                Especialidad = request.Especialidad,
                Odontologo = request.Doctor,
                Motivo = request.Motivo,
                Estado = "Pendiente"
            };

            _context.Citas.Add(nuevaCita);
            await _context.SaveChangesAsync();

            return Ok(nuevaCita);
        }


        // ⬆⬆⬆ FIN DEL MÉTODO NUEVO ⬆⬆⬆
    }
}
