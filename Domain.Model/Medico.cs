using System;
using System.Text.RegularExpressions;

namespace Domain.Model
{
    public class Medico : Usuario
    {
        public string NroMatricula { get; private set; } = string.Empty;
        public int IdEspecialidad { get; private set; }
        public Especialidad? Especialidad { get; private set; }

        // Propiedades de conveniencia que mapean a la clase base Usuario
        public string NombreMedico
        {
            get => Nombre;
            private set => SetNombre(value);
        }

        public string ApellidoMedico
        {
            get => Apellido;
            private set => SetApellido(value);
        }

        public string TelefonoMedico
        {
            get => Telefono;
            private set => SetTelefono(value);
        }

        private Medico()
        {
            SetRol("MEDICO");
        }

        public Medico(string nroMatricula, string nombreMedico, string apellidoMedico, string telefonoMedico, int idEspecialidad, Especialidad especialidad,
            string? nombreUsuario = null, string? contrasena = null)
        {
            SetNroMatricula(nroMatricula);
            SetNombre(nombreMedico);
            SetApellido(apellidoMedico);
            SetTelefono(telefonoMedico);
            SetIdEspecialidad(idEspecialidad);
            SetEspecialidad(especialidad);

            // Asignación de credenciales por defecto usando la matrícula si no se pasan parámetros
            SetNombreUsuario(string.IsNullOrWhiteSpace(nombreUsuario) ? nroMatricula : nombreUsuario);
            SetContrasena(string.IsNullOrWhiteSpace(contrasena) ? nroMatricula : contrasena);
            SetRol("MEDICO");
        }

        public void SetNroMatricula(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new ArgumentException("El número de matrícula no puede ser nulo o vacío.", nameof(matricula));

            if (!Regex.IsMatch(matricula.Trim(), @"^MAT-\d{4}$"))
                throw new ArgumentException("El formato de la matrícula debe ser MAT-XXXX, donde XXXX son 4 números del 0 al 9 (ejemplo: MAT-1001).", nameof(matricula));

            NroMatricula = matricula.Trim().ToUpper();
        }

        public void SetNombreMedico(string nombre) => SetNombre(nombre);

        public void SetApellidoMedico(string apellido) => SetApellido(apellido);

        public void SetTelefonoMedico(string telefono) => SetTelefono(telefono);

        public void SetIdEspecialidad(int idEspecialidad)
        {
            if (idEspecialidad <= 0)
                throw new ArgumentException("El Id de especialidad debe ser mayor a 0", nameof(idEspecialidad));
            IdEspecialidad = idEspecialidad;
        }

        public void SetEspecialidad(Especialidad especialidad)
        {
            if (especialidad == null)
                throw new ArgumentException("La especialidad ingresada no es válida o no existe.", nameof(especialidad));

            Especialidad = especialidad;
        }
    }
}