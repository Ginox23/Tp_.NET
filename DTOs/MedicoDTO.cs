namespace DTOs
{
    public class MedicoDTO
    {
        // Funciona para la creacion y todas las demas acciones, ya que la matricula es el identificador
        public required string NombreMedico { get; set; }
        public required string ApellidoMedico { get; set; }
        public required string NroMatricula { get; set; }
        public required string TelefonoMedico { get; set; }
        public required int IdEspecialidad { get; set; }
        public required EspecialidadDTO Especialidad { get; set; }
    }
}
