namespace DTOs
{
    public class EspecialidadDTO
    {
        // no se hace constructor para la 1ra entrega, los 2 CRUD necesarios son Paciente y Medico
        public int IdEspecialidad { get; set; }
        public required string NombreEspecialidad { get; set; }
        public required string Description { get; set; }
    }
}