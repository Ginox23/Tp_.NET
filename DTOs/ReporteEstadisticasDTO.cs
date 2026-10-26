using System;
using System.Collections.Generic;

namespace DTOs
{
    public class ConteoItemDTO
    {
        public string Etiqueta { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public double Porcentaje { get; set; }
    }

    public class ReporteEstadisticasDTO
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int TotalTurnos { get; set; }
        public int Confirmados { get; set; }
        public int Pendientes { get; set; }
        public int Cancelados { get; set; }
        public List<ConteoItemDTO> PorEspecialidad { get; set; } = new();
        public List<ConteoItemDTO> PorEstado { get; set; } = new();
        public List<ConteoItemDTO> PorMedico { get; set; } = new();
    }
}
