using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormGestionAdmin : Form
    {
        private UsuarioDTO? _usuarioSeleccionado;

        public FormGestionAdmin()
        {
            InitializeComponent();
        }

        private async void FormGestionAdmin_Load(object sender, EventArgs e)
        {
            await CargarUsuariosAsync();
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string username = txtNombreUsuario.Text.Trim();
            lblMensajeAccion.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                lblInfoUsuario.ForeColor = Color.Red;
                lblInfoUsuario.Text = "Por favor ingrese un nombre de usuario.";
                btnBajaLogica.Visible = false;
                btnActivar.Visible = false;
                _usuarioSeleccionado = null;
                return;
            }

            lblInfoUsuario.ForeColor = Color.Blue;
            lblInfoUsuario.Text = "Buscando...";

            var (exito, usuario, mensaje) = await ApiClient.BuscarUsuarioPorNombreAsync(username);

            if (exito && usuario != null)
            {
                _usuarioSeleccionado = usuario;
                ActualizarFichaUsuario(usuario);
            }
            else
            {
                _usuarioSeleccionado = null;
                lblInfoUsuario.ForeColor = Color.Red;
                lblInfoUsuario.Text = mensaje;
                btnBajaLogica.Visible = false;
                btnActivar.Visible = false;
            }
        }

        private void ActualizarFichaUsuario(UsuarioDTO usuario)
        {
            string estado = usuario.Activo ? "ACTIVO" : "INACTIVO (Baja Lógica)";
            Color colorEstado = usuario.Activo ? Color.Green : Color.Crimson;

            lblInfoUsuario.ForeColor = Color.Black;
            lblInfoUsuario.Text = $"Usuario: {usuario.NombreUsuario}  |  Rol: {usuario.Rol}  |  Estado: {estado}  |  Nombre: {usuario.NombreCompleto}";

            if (usuario.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                btnBajaLogica.Visible = false;
                btnActivar.Visible = false;
                lblMensajeAccion.ForeColor = Color.OrangeRed;
                lblMensajeAccion.Text = "Los usuarios Administradores no pueden ser dados de baja.";
            }
            else if (usuario.Activo)
            {
                btnBajaLogica.Visible = true;
                btnActivar.Visible = false;
                lblMensajeAccion.Text = string.Empty;
            }
            else
            {
                btnBajaLogica.Visible = false;
                btnActivar.Visible = true;
                lblMensajeAccion.Text = string.Empty;
            }
        }

        private async void btnBajaLogica_Click(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null) return;

            var confirm = MessageBox.Show(
                $"¿Está seguro de que desea dar de BAJA LÓGICA al usuario '{_usuarioSeleccionado.NombreUsuario}'?\n\nEl usuario no podrá volver a iniciar sesión hasta ser reactivado.",
                "Confirmar Baja Lógica",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            btnBajaLogica.Enabled = false;
            var (exito, mensaje) = await ApiClient.BajaLogicaUsuarioAsync(_usuarioSeleccionado.NombreUsuario);
            btnBajaLogica.Enabled = true;

            if (exito)
            {
                _usuarioSeleccionado.Activo = false;
                ActualizarFichaUsuario(_usuarioSeleccionado);
                lblMensajeAccion.ForeColor = Color.ForestGreen;
                lblMensajeAccion.Text = mensaje;
                await CargarUsuariosAsync();
            }
            else
            {
                lblMensajeAccion.ForeColor = Color.Red;
                lblMensajeAccion.Text = mensaje;
            }
        }

        private async void btnActivar_Click(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null) return;

            btnActivar.Enabled = false;
            var (exito, mensaje) = await ApiClient.ActivarUsuarioAsync(_usuarioSeleccionado.NombreUsuario);
            btnActivar.Enabled = true;

            if (exito)
            {
                _usuarioSeleccionado.Activo = true;
                ActualizarFichaUsuario(_usuarioSeleccionado);
                lblMensajeAccion.ForeColor = Color.ForestGreen;
                lblMensajeAccion.Text = mensaje;
                await CargarUsuariosAsync();
            }
            else
            {
                lblMensajeAccion.ForeColor = Color.Red;
                lblMensajeAccion.Text = mensaje;
            }
        }

        private async void btnVerPacientes_Click(object sender, EventArgs e)
        {
            await CargarUsuariosPorRolAsync("PACIENTE");
        }

        private async void btnVerMedicosUsuarios_Click(object sender, EventArgs e)
        {
            await CargarUsuariosPorRolAsync("MEDICO");
        }

        private async void btnVerUsuarios_Click(object sender, EventArgs e)
        {
            await CargarUsuariosAsync();
        }

        private async void btnVerEspecialidades_Click(object sender, EventArgs e)
        {
            await CargarEspecialidadesAsync();
        }
        private void btnVerDetallesAtencion_Click(object? sender,EventArgs e)
        {
            using var form = new FormDetalleAtencion();
            form.ShowDialog(this);
        }
        private async Task CargarUsuariosPorRolAsync(string rol)
        {
            string rolDisplay = rol.ToUpperInvariant();
            lblTituloGrilla.Text = $"Cargando usuarios del rol {rolDisplay}...";
            var usuarios = await ApiClient.ObtenerUsuariosPorRolAsync(rolDisplay);

            var vista = usuarios.Select(u => new
            {
                ID = u.IdUsuario,
                Usuario = u.NombreUsuario,
                Rol = u.Rol,
                Nombre = u.NombreCompleto,
                Telefono = u.Telefono ?? "N/A",
                Identificador = u.IdentificadorEspecifico ?? "N/A",
                Estado = u.Activo ? "Activo" : "Baja Lógica"
            }).ToList();

            dgvResultados.DataSource = null;
            dgvResultados.DataSource = vista;
            lblTituloGrilla.Text = $"Listado de Usuarios [{rolDisplay}] ({vista.Count} encontrados)";
        }

        private async Task CargarUsuariosAsync()
        {
            lblTituloGrilla.Text = "Cargando todos los usuarios...";
            var usuarios = await ApiClient.ObtenerTodosLosUsuariosAsync();

            var vista = usuarios.Select(u => new
            {
                ID = u.IdUsuario,
                Usuario = u.NombreUsuario,
                Rol = u.Rol,
                Nombre = u.NombreCompleto,
                Telefono = u.Telefono ?? "N/A",
                Identificador = u.IdentificadorEspecifico ?? "N/A",
                Estado = u.Activo ? "Activo" : "Baja Lógica"
            }).ToList();

            dgvResultados.DataSource = null;
            dgvResultados.DataSource = vista;
            lblTituloGrilla.Text = $"Listado de Todos los Usuarios ({vista.Count} registros encontrados)";
        }

        private async Task CargarEspecialidadesAsync()
        {
            lblTituloGrilla.Text = "Cargando especialidades...";
            var especialidades = await ApiClient.ObtenerEspecialidadesAsync();

            var vista = especialidades
                .OrderBy(e => e.IdEspecialidad)
                .Select(e => new
            {
                ID = e.IdEspecialidad,
                Nombre = e.NombreEspecialidad,
                Descripcion = e.Description
            }).ToList();

            dgvResultados.DataSource = null;
            dgvResultados.DataSource = vista;
            lblTituloGrilla.Text = $"Listado de Especialidades ({vista.Count} registros encontrados)";
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCerrarSesionAdmin_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "¿Está seguro de que desea cerrar la sesión de administrador?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                ApiClient.CerrarSesion();
                this.Close();
            }
        }
    }
}
