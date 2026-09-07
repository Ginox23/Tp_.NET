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
        public string Nombre { get; protected set; } = string.Empty;
        public string Apellido { get; protected set; } = string.Empty;
        public string Telefono { get; protected set; } = string.Empty;
        public bool Activo { get; protected set; } = true;

        protected Usuario() { }

        public void Desactivar()
        {
            Activo = false;
        }

        public void Activar()
        {
            Activo = true;
        }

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
            NombreUsuario = nombreUsuario.Trim();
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

        public void SetNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede ser nulo o vacío.", nameof(nombre));
            Nombre = nombre.Trim();
        }

        public void SetApellido(string apellido)
        {
            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido no puede ser nulo o vacío.", nameof(apellido));
            Apellido = apellido.Trim();
        }

        public void SetTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono no puede ser nulo o vacío.", nameof(telefono));
            Telefono = telefono.Trim();
        }
    }
}