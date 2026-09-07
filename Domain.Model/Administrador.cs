using System;

namespace Domain.Model
{
    public class Administrador : Usuario
    {
        public Administrador()
        {
            SetRol("ADMIN");
            SetNombre("Admin");
            SetApellido("Sistema");
            SetTelefono("0000000000");
        }

        public Administrador(string nombreUsuario, string contrasena, string nombre = "Admin", string apellido = "Sistema", string telefono = "0000000000")
        {
            SetNombreUsuario(nombreUsuario);
            SetContrasena(contrasena);
            SetRol("ADMIN");
            SetNombre(nombre);
            SetApellido(apellido);
            SetTelefono(telefono);
        }
    }
}