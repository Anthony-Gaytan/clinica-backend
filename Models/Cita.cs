namespace ClinicaBackend.Models
{
    public class Cita
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        // Fecha y hora completas de la cita
        public DateTime FechaHora { get; set; }

        // NUEVOS CAMPOS
        public string Especialidad { get; set; } = string.Empty;
        public string Odontologo { get; set; } = string.Empty;

        public string Motivo { get; set; } = string.Empty;
        public string Estado { get; set; } = "Pendiente";
    }
}
