namespace DTOs
{
    public class MedicoDTO
    {
        public required string NombreMedico { get; set; }
        public required string ApellidoMedico { get; set; }
        public required string NroMatricula { get; set; }
        public required string TelefonoMedico { get; set; }
        public required int IdEspecialidad { get; set; }
        public EspecialidadDTO? Especialidad { get; set; }

        // Propiedad agregada para mostrar en el ComboBox
        public string NombreCompleto => $"{ApellidoMedico}, {NombreMedico}";
    }
}