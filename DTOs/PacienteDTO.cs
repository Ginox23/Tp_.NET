namespace DTOs
{
    public class PacienteDTO
    {
        public required int IdPaciente { get; set; }
        public required string NombrePaciente { get; set; }
        public required string ApellidoPaciente { get; set; }
        public required string DireccionPaciente { get; set; }
        public required string TelefonoPaciente { get; set; }
        public required string EmailPaciente { get; set; }
        public required string FechaNacPaciente { get; set; }
        public required string DniPaciente { get; set; }
        public required string FechaAltaPaciente { get; set; }
    }
}