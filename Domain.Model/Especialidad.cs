namespace Domain.Model
{
    public class Especialidad
    {
        public int IdEspecialidad { get; private set; }
        public string NombreEspecialidad { get; private set; }

        public Especialidad(int idEspecialidad, string nombreEspecialidad)
        {
            SetIdEspecialidad(idEspecialidad);
            SetNombreEspecialidad(nombreEspecialidad);
        }

        public void SetIdEspecialidad(int idEspecialidad)
        {
            if (idEspecialidad < 0)
                throw new ArgumentException("El Id debe ser mayor que 0.", nameof(idEspecialidad));
            IdEspecialidad = idEspecialidad;
        }

        public void SetNombreEspecialidad(string nombreEspecialidad)
        {
            if (string.IsNullOrWhiteSpace(nombreEspecialidad))
                throw new ArgumentException("El nombre del país no puede ser nulo o vacío.", nameof(nombreEspecialidad));
            NombreEspecialidad = nombreEspecialidad;
        }
    }
}