using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public abstract class Usuario
    {
        public int IdUsuario { get; protected set; }
        public string NombreUsuario { get; protected set; } = string.Empty;
        public string Contrasena { get; protected set; } = string.Empty;
        public string Rol { get; protected set; } = string.Empty; // "ADMIN", "MEDICO", "PACIENTE"

        protected Usuario() { }

        public void SetIdUsuario(int idUsuario)
        {
            if (idUsuario < 0)
                throw new ArgumentException("El Id debe ser mayor o igual a 0.", nameof(idUsuario));
            IdUsuario = idUsuario;
        }

        public void SetNombreUsuario(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("El nombre de usuario no puede ser nulo o vacío.", nameof(nombreUsuario));
            NombreUsuario = nombreUsuario;
        }

        public void SetContrasena(string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
                throw new ArgumentException("La contraseña no puede ser nula o vacía.", nameof(contrasena));
            Contrasena = contrasena;
        }

        public void SetRol(string rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
                throw new ArgumentException("El rol no puede ser nulo o vacío.", nameof(rol));
            Rol = rol.ToUpper();
        }
    }
}