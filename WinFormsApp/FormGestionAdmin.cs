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
        private List<UsuarioPendienteDTO> _solicitudesPendientes = new();

        public FormGestionAdmin()
        {
            InitializeComponent();
        }

        private async void FormGestionAdmin_Load(object sender, EventArgs e)
        {
            await CargarUsuariosAsync();
        }

        private void OcultarBotonesAccionSolicitudes()
        {
            btnAprobarSolicitud.Visible = false;
            btnRechazarSolicitud.Visible = false;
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
            OcultarBotonesAccionSolicitudes();
            await CargarUsuariosPorRolAsync("PACIENTE");
        }

        private async void btnVerMedicosUsuarios_Click(object sender, EventArgs e)
        {
            OcultarBotonesAccionSolicitudes();
            await CargarUsuariosPorRolAsync("MEDICO");
        }

        private async void btnVerUsuarios_Click(object sender, EventArgs e)
        {
            OcultarBotonesAccionSolicitudes();
            await CargarUsuariosAsync();
        }

        private async void btnVerEspecialidades_Click(object sender, EventArgs e)
        {
            OcultarBotonesAccionSolicitudes();
            await CargarEspecialidadesAsync();
        }

        private void btnVerDetallesAtencion_Click(object? sender, EventArgs e)
        {
            using var form = new FormDetalleAtencion();
            form.ShowDialog(this);
        }

        private async void btnVerSolicitudesPendientes_Click(object sender, EventArgs e)
        {
            await CargarSolicitudesPendientesAsync();
        }

        private async Task CargarSolicitudesPendientesAsync()
        {
            lblTituloGrilla.Text = "Cargando solicitudes de registro pendientes...";
            btnAprobarSolicitud.Visible = false;
            btnRechazarSolicitud.Visible = false;

            try
            {
                var token = ApiClient.SesionActual?.Token;
                var pendientes = await API.Clients.UsuarioApiClient.GetPendientesAsync(token);
                _solicitudesPendientes = pendientes.ToList();

                var vista = _solicitudesPendientes.Select(s => new
                {
                    ID = s.IdUsuario,
                    Usuario = s.NombreUsuario,
                    Rol = s.Rol,
                    Nombre = s.NombreCompleto,
                    Identificador = s.Rol.Equals("PACIENTE", StringComparison.OrdinalIgnoreCase)
                        ? $"DNI: {s.Dni}"
                        : $"Matrícula: {s.NroMatricula}",
                    Estado = "Pendiente de Aprobación"
                }).ToList();

                dgvResultados.DataSource = null;
                dgvResultados.DataSource = vista;
                lblTituloGrilla.Text = $"Solicitudes de Registro Pendientes ({vista.Count} encontradas)";

                if (vista.Count > 0)
                {
                    btnAprobarSolicitud.Visible = true;
                    btnRechazarSolicitud.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar solicitudes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAprobarSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvResultados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud de la grilla para aprobar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string username = dgvResultados.SelectedRows[0].Cells["Usuario"].Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(username)) return;

            var confirm = MessageBox.Show($"¿Desea aprobar la solicitud del usuario '{username}'?", "Aprobar Solicitud", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                btnAprobarSolicitud.Enabled = false;
                var token = ApiClient.SesionActual?.Token;
                await API.Clients.UsuarioApiClient.ActivarAsync(username, token);
                MessageBox.Show($"¡Usuario '{username}' aprobado y activado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarSolicitudesPendientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aprobar solicitud: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAprobarSolicitud.Enabled = true;
            }
        }

        private async void btnRechazarSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvResultados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud de la grilla para rechazar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvResultados.SelectedRows[0].Cells["ID"].Value);
            string username = dgvResultados.SelectedRows[0].Cells["Usuario"].Value?.ToString() ?? string.Empty;

            var confirm = MessageBox.Show($"¿Está seguro de que desea rechazar y eliminar la solicitud de '{username}'?", "Rechazar Solicitud", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                btnRechazarSolicitud.Enabled = false;
                var token = ApiClient.SesionActual?.Token;
                await API.Clients.UsuarioApiClient.RechazarAsync(id, token);
                MessageBox.Show($"La solicitud de '{username}' fue rechazada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarSolicitudesPendientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al rechazar solicitud: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRechazarSolicitud.Enabled = true;
            }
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
                Estado = u.Activo ? "Activo" : "Inactivo"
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
                Estado = u.Activo ? "Activo" : "Inactivo"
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
