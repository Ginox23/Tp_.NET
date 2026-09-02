namespace Domain.Model
{
    public class Especialidad
    {
        public int IdEspecialidad { get; private set; }
        public string NombreEspecialidad { get; private set; }
        public string Description { get; private set; }

        public Especialidad(int idEspecialidad, string nombreEspecialidad,string description)
        {
            SetIdEspecialidad(idEspecialidad);
            SetNombreEspecialidad(nombreEspecialidad);
            SetDescription(description);
        }

        public void SetIdEspecialidad(int idEspecialidad)
        {
            if (idEspecialidad < 0)
                throw new ArgumentException("El Id debe ser mayor o igual que 0.", nameof(idEspecialidad));
            IdEspecialidad = idEspecialidad;
        }

        public void SetNombreEspecialidad(string nombreEspecialidad)
        {
            if (string.IsNullOrWhiteSpace(nombreEspecialidad))
                throw new ArgumentException("El nombre de la especialidad no puede ser nulo o vacío.", nameof(nombreEspecialidad));
            NombreEspecialidad = nombreEspecialidad;
        }

        public void SetDescription(string desc)
        {
            if(string.IsNullOrWhiteSpace(desc))
                throw new ArgumentException("La descripcion no puede ser nula o vacia", nameof(desc));
            Description = desc;
        }
    }
}