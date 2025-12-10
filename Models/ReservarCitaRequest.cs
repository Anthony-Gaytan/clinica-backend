namespace ClinicaBackend.Models
{
    public class ReservarCitaRequest
    {
        public int PacienteId { get; set; }
        public string Especialidad { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;   // "2025-12-10"
        public string Hora { get; set; } = string.Empty;    // "15:30"
        public string Motivo { get; set; } = string.Empty;
    }
}
