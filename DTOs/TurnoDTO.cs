namespace DTOs

{   public class TurnoDTO
    {
    public int IdAtencion { get; set; }
    public DateTime FechaAtencion { get; set; }
    public string HoraAtencion { get; set; }
    public int NroIngresoAtencion { get; set; }
    public string NombrePaciente { get; set; }
    public string ApellidoPaciente { get; set; }
    public string DniPaciente { get; set; }
    public string NombreMedico { get; set; }
    public string NroMatricula { get; set; }
    public string Estado { get; set; }
    }
}