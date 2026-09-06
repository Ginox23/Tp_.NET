using System.Text.RegularExpressions;

namespace Domain.Model
{
    public class Paciente : Usuario
    {
        public int IdPaciente => IdUsuario;

        public string NombrePaciente { get; private set; } = string.Empty;
        public string ApellidoPaciente { get; private set; } = string.Empty;
        public string DireccionPaciente { get; private set; } = string.Empty;
        public string TelefonoPaciente { get; private set; } = string.Empty;
        public string EmailPaciente { get; private set; } = string.Empty;
        public DateTime FechaNacPaciente { get; private set; }
        public string DniPaciente { get; private set; } = string.Empty;
        public DateTime FechaAltaPaciente { get; private set; }

        private Paciente()
        {
            SetRol("PACIENTE");
        }

        public Paciente(string nombrePaciente, string apellidoPaciente, string direccionPaciente, string telefonoPaciente,
            string emailPaciente, DateTime fechaNacPaciente, string dniPaciente, DateTime fechaAltaPaciente,
            int idPaciente = 0, string? nombreUsuario = null, string? contrasena = null)
        {
            if (idPaciente > 0) SetIdPaciente(idPaciente);
            SetDniPaciente(dniPaciente);
            SetNombrePaciente(nombrePaciente);
            SetApellidoPaciente(apellidoPaciente);
            SetDireccionPaciente(direccionPaciente);
            SetTelefonoPaciente(telefonoPaciente);
            SetEmailPaciente(emailPaciente);
            SetFechaNacPaciente(fechaNacPaciente);
            this.FechaAltaPaciente = fechaAltaPaciente == default ? DateTime.Now : fechaAltaPaciente;

            SetNombreUsuario(string.IsNullOrWhiteSpace(nombreUsuario) ? dniPaciente : nombreUsuario);
            SetContrasena(string.IsNullOrWhiteSpace(contrasena) ? dniPaciente : contrasena);
            SetRol("PACIENTE");
        }

        public void SetIdPaciente(int idPaciente)
        {
            SetIdUsuario(idPaciente);
        }

        public void SetDniPaciente(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI no puede ser nulo o vacío.", nameof(dni));
            if (dni.Length != 8)
                throw new ArgumentException("El DNI debe tener 8 dígitos.", nameof(dni));
            DniPaciente = dni;
        }

        public void SetNombrePaciente(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede ser nulo o vacío.", nameof(nombre));
            NombrePaciente = nombre;
        }

        public void SetApellidoPaciente(string apellido)
        {
            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido no puede ser nulo o vacío.", nameof(apellido));
            ApellidoPaciente = apellido;
        }

        public void SetDireccionPaciente(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                throw new ArgumentException("La dirección no puede ser nula o vacía.", nameof(direccion));
            DireccionPaciente = direccion;
        }

        public void SetTelefonoPaciente(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede ser nulo o vacío.", nameof(telefono));
            TelefonoPaciente = telefono;
        }

        public void SetEmailPaciente(string email)
        {
            if (!EsEmailValido(email))
                throw new ArgumentException("El email no tiene un formato válido.", nameof(email));
            EmailPaciente = email;
        }

        private static bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public void SetFechaNacPaciente(DateTime fechaNac)
        {
            if (fechaNac == default)
                throw new ArgumentException("La fecha de nacimiento no puede ser nula.", nameof(fechaNac));

            if (fechaNac > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no puede ser futura.", nameof(fechaNac));

            FechaNacPaciente = fechaNac;
        }
    }
}