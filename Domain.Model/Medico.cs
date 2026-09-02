namespace Domain.Model
{
    public class Medico
    {
        public string NroMatricula { get; private set; } = string.Empty;
        public string NombreMedico { get; private set; } = string.Empty;
        public string ApellidoMedico { get; private set; } = string.Empty;
        public string TelefonoMedico { get; private set; } = string.Empty;
        public int IdEspecialidad { get; private set; }
        public  Especialidad Especialidad { get; private set; }

        private Medico()
        {

        }

        public Medico(string nroMatricula, string nombreMedico, string apellidoMedico, string telefonoMedico, int idEspecialidad,Especialidad especialidad)
        {
            SetNroMatricula(nroMatricula);
            SetNombreMedico(nombreMedico);
            SetApellidoMedico(apellidoMedico);
            SetTelefonoMedico(telefonoMedico);
            SetIdEspecialidad(idEspecialidad);
            SetEspecialidad(especialidad);
        }

        public void SetNroMatricula(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                throw new ArgumentException("El número de matrícula no puede ser nulo o vacío.", nameof(matricula));

            // Puedes agregar aquí alguna validación extra de formato si lo necesitas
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
            if(idEspecialidad <= 0)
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
