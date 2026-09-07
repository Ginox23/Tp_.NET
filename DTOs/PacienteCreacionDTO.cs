

namespace DTOs
{
    public class PacienteCreacionDTO
    {
        // IdPaciente no requerido por el cliente al crear; se asigna automáticamente en la persistencia.
        // FechaAltaPaciente no requerido por el cliente al crear; se asigna automáticamente en la persistencia.
        public required string NombrePaciente { get; set; }
        public required string ApellidoPaciente { get; set; }
        public required string DireccionPaciente { get; set; }
        public required string TelefonoPaciente { get; set; }
        public required string EmailPaciente { get; set; }
        public required string FechaNacPaciente { get; set; }
        public required string DniPaciente { get; set; }
        public required string Contrasena { get; set; }
    }
}