using System;

namespace DTOs
{
    public class CrearTurnoDTO
    {
        public int IdPaciente { get; set; }
        public string NroMatricula { get; set; }
        public DateTime FechaHora { get; set; }
    }
}