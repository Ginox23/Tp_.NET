using System;
using System.Text.RegularExpressions;

namespace Domain.Model
{
    public class Paciente : Usuario
    {
        public int IdPaciente => IdUsuario;

        // Propiedades de conveniencia mapeadas a la clase base Usuario
        public string NombrePaciente
        {
            get => Nombre;
            private set => SetNombre(value);
        }

        public string ApellidoPaciente
        {
            get => Apellido;
            private set => SetApellido(value);
        }

        public string TelefonoPaciente
        {
            get => Telefono;
            private set => SetTelefono(value);
        }

        public string DireccionPaciente { get; private set; } = string.Empty;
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
            SetNombre(nombrePaciente);
            SetApellido(apellidoPaciente);
            SetDireccionPaciente(direccionPaciente);
            SetTelefono(telefonoPaciente);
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
            if (dni.Length < 7 || dni.Length > 8)
                throw new ArgumentException("El DNI debe tener entre 7 y 8 dígitos.", nameof(dni));
            DniPaciente = dni;
        }

        public void SetNombrePaciente(string nombre) => SetNombre(nombre);

        public void SetApellidoPaciente(string apellido) => SetApellido(apellido);

        public void SetTelefonoPaciente(string telefono) => SetTelefono(telefono);

        public void SetDireccionPaciente(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                throw new ArgumentException("La dirección no puede ser nula o vacía.", nameof(direccion));
            DireccionPaciente = direccion;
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