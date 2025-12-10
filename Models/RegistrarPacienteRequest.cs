namespace ClinicaBackend.Models
{
    public class RegistrarPacienteRequest
    {
        public string Documento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
