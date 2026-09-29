using DTOs;

namespace Blazor.Server.Services
{
    public class UserSessionService
    {
        public UserSessionDto? Usuario { get; private set; }

        public bool EstaLogueado => Usuario != null;

        public bool EsAdministrador =>
            Usuario?.Rol.Equals(
                "ADMIN",
                StringComparison.OrdinalIgnoreCase) == true;

        public bool EsMedico =>
            Usuario?.Rol.Equals(
                "Medico",
                StringComparison.OrdinalIgnoreCase) == true;
        public bool EsPaciente =>
            Usuario?.Rol.Equals(
                "PACIENTE",
                StringComparison.OrdinalIgnoreCase) == true;

        public event Action? OnChange;

        public void IniciarSesion(UserSessionDto usuario)
        {
            Usuario = usuario;
            OnChange?.Invoke();
        }

        public void CerrarSesion()
        {
            Usuario = null;
            OnChange?.Invoke();
        }
    }
}