using System;

namespace Domain.Model
{

    public enum EstadoAtencion
    {
        PENDIENTE,
        CONFIRMADA,
        CANCELADA
    }
    public class Atencion
    {
        public int IdAtencion { get; private set; }
        public DateTime FechaAtencion { get; private set; }
        public string HoraAtencion { get; private set; } = string.Empty;
        public int NroIngresoAtencion { get; private set; }

        public int IdPaciente { get; private set; }
        public Paciente Paciente { get; private set; } = null!;

        // Clave foránea que referencia al IdUsuario/IdMedico
        public int IdMedico { get; private set; }
        public Medico Medico { get; private set; } = null!;
        public EstadoAtencion Estado { get; private set; }

        private Atencion()
        {
        }

        public Atencion(int idAtencion, DateTime fechaAtencion, string horaAtencion, int nroIngresoAtencion,
            int idPaciente, Paciente paciente, int idMedico, Medico medico, EstadoAtencion estado = EstadoAtencion.PENDIENTE)
        {
            SetIdAtencion(idAtencion);
            SetFechaAtencion(fechaAtencion);
            SetHoraAtencion(horaAtencion);
            SetNroIngreso(nroIngresoAtencion);
            SetEstado(estado);
            SetIdPaciente(idPaciente);
            SetPaciente(paciente);
            SetIdMedico(idMedico);
            SetMedico(medico);
        }

        public void SetIdAtencion(int id)
        {
            if (id < 0)
                throw new ArgumentException("El id debe ser mayor o igual que 0", nameof(id));
            IdAtencion = id;
        }

        public void SetFechaAtencion(DateTime fecha)
        {
            if (fecha == default)
                throw new ArgumentException("La fecha de atención no puede ser nula.", nameof(fecha));
            FechaAtencion = fecha;
        }

        public void SetHoraAtencion(string hora)
        {
            if (string.IsNullOrWhiteSpace(hora))
                throw new ArgumentException("La hora de atención no puede ser nula o vacía.", nameof(hora));
            HoraAtencion = hora;
        }

        public void SetNroIngreso(int nroIngreso)
        {
            if (nroIngreso <= 0)
                throw new ArgumentException("El nro de ingreso debe ser mayor que 0", nameof(nroIngreso));
            NroIngresoAtencion = nroIngreso;
        }

        public void SetIdPaciente(int idPaciente)
        {
            if (idPaciente <= 0)
                throw new ArgumentException("El id del paciente debe ser mayor que 0", nameof(idPaciente));
            IdPaciente = idPaciente;
        }

        public void SetPaciente(Paciente paciente)
        {
            if (paciente == null)
                throw new ArgumentException("El paciente no puede ser nulo", nameof(paciente));
            Paciente = paciente;
        }

        public void SetIdMedico(int idMedico)
        {
            if (idMedico <= 0)
                throw new ArgumentException("El id del médico debe ser mayor que 0", nameof(idMedico));
            IdMedico = idMedico;
        }

        public void SetMedico(Medico medico)
        {
            if (medico == null)
                throw new ArgumentException("El medico no puede ser nulo", nameof(medico));
            Medico = medico;
        }
        public void SetEstado(EstadoAtencion estado)
        {
            Estado = estado;
        }
    }
}