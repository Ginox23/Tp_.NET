using System;

namespace DTOs
{
    public class CreateMedicoDTO
    {
        public required string NroMatricula { get; set; }
        public required string NombreMedico { get; set; }
        public required string ApellidoMedico { get; set; }
        public required string TelefonoMedico { get; set; }
        public int IdEspecialidad { get; set; }
    }
}