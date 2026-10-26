using System;
using System.Collections.Generic;

namespace DTOs
{
    public class AtencionLiquidacionDTO
    {
        public int IdAtencion { get; set; }
        public DateTime FechaAtencion { get; set; }
        public string HoraAtencion { get; set; } = string.Empty;
        public string PacienteNombre { get; set; } = string.Empty;
        public string PacienteDni { get; set; } = string.Empty;
        public string MedicoNombre { get; set; } = string.Empty;
        public string NroMatricula { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal TotalAtencion { get; set; }
        public List<DetalleAtencionDTO> Detalles { get; set; } = new();
    }

    public class ReporteLiquidacionDTO
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string? NroMatricula { get; set; }
        public string? MedicoNombre { get; set; }
        public int TotalAtenciones { get; set; }
        public int TotalPrestaciones { get; set; }
        public decimal MontoTotalFacturado { get; set; }
        public List<AtencionLiquidacionDTO> Atenciones { get; set; } = new();
    }
}
