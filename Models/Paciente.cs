using System.Text.Json.Serialization;

namespace ClinicaBackend.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        public string Documento { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public string Password { get; set; } = string.Empty;

        // 👇 Para evitar ciclo Paciente ↔ Citas al serializar a JSON
        [JsonIgnore]
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
