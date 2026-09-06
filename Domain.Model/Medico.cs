namespace Domain.Model
{
    public class Medico : Usuario
    {
        public string NroMatricula { get; private set; } = string.Empty;
        public string NombreMedico { get; private set; } = string.Empty;
        public string ApellidoMedico { get; private set; } = string.Empty;
        public string TelefonoMedico { get; private set; } = string.Empty;
        public int IdEspecialidad { get; private set; }
        public Especialidad? Especialidad { get; private set; }

        private Medico()
        {
            SetRol("MEDICO");
        }

        public Medico(string nroMatricula, string nombreMedico, string apellidoMedico, string telefonoMedico, int idEspecialidad, Especialidad especialidad,
            string? nombreUsuario = null, string? contrasena = null)
        {
            SetNroMatricula(nroMatricula);
            SetNombreMedico(nombreMedico);
            SetApellidoMedico(apellidoMedico);
            SetTelefonoMedico(telefonoMedico);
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

            NroMatricula = matricula;
        }

        public void SetNombreMedico(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del médico no puede ser nulo o vacío.", nameof(nombre));
            NombreMedico = nombre;
        }

        public void SetApellidoMedico(string apellido)
        {
            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido del médico no puede ser nulo o vacío.", nameof(apellido));
            ApellidoMedico = apellido;
        }

        public void SetTelefonoMedico(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede ser nulo o vacío.", nameof(telefono));
            TelefonoMedico = telefono;
        }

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