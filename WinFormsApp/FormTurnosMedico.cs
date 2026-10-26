using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormTurnosMedico : Form
    {
        private List<TurnoDTO> _turnos = new();

        public FormTurnosMedico()
        {
            InitializeComponent();
        }

        private async void FormTurnosMedico_Load(object sender, EventArgs e)
        {
            await CargarTurnosAsync();
        }

        private async Task CargarTurnosAsync()
        {
            var sesion = ApiClient.SesionActual;
            if (sesion == null)
            {
                MessageBox.Show("No hay una sesión activa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            try
            {
                if (sesion.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    lblTitulo.Text = "📋 Todos los Turnos del Sistema";
                    var resultado = await ApiClient.ObtenerTodasLasAtencionesAsync();
                    _turnos = resultado.OrderByDescending(t => t.FechaAtencion).ThenBy(t => t.HoraAtencion).ToList();
                }
                else if (sesion.Rol.Equals("MEDICO", StringComparison.OrdinalIgnoreCase))
                {
                    lblTitulo.Text = "🩺 Mis Turnos Asignados";
                    var nroMatricula = sesion.IdentificadorEspecifico;
                    if (string.IsNullOrWhiteSpace(nroMatricula))
                    {
                        MessageBox.Show("No se encontró la matrícula asociada al médico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var resultado = await ApiClient.ObtenerTurnosMedicoAsync(nroMatricula);
                    _turnos = resultado.OrderByDescending(t => t.FechaAtencion).ThenBy(t => t.HoraAtencion).ToList();
                }

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = _turnos.Select(t => new
                {
                    t.IdAtencion,
                    Fecha = t.FechaAtencion.ToString("dd/MM/yyyy"),
                    Hora = t.HoraAtencion,
                    Médico = t.NombreMedico,
                    Paciente = $"{t.NombrePaciente} {t.ApellidoPaciente}",
                    DNI = t.DniPaciente,
                    Estado = t.Estado,
                    Ingreso = $"#{t.NroIngresoAtencion}"
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar turnos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await CargarTurnosAsync();
        }

        private void btnDetalles_Click(object sender, EventArgs e)
        {
            int? idSeleccionado = null;
            if (dgvTurnos.SelectedRows.Count > 0 && dgvTurnos.SelectedRows[0].Cells["IdAtencion"] != null)
            {
                idSeleccionado = Convert.ToInt32(dgvTurnos.SelectedRows[0].Cells["IdAtencion"].Value);
            }

            using (var form = new FormDetalleAtencion(idSeleccionado))
            {
                form.ShowDialog();
            }
        }

        private async void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un turno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idAtencion = Convert.ToInt32(dgvTurnos.SelectedRows[0].Cells["IdAtencion"].Value);

            try
            {
                await API.Clients.AtencionApiClient.ConfirmarAsync(idAtencion, ApiClient.SesionActual?.Token);
                MessageBox.Show("Turno confirmado exitosamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarTurnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al confirmar el turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un turno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idAtencion = Convert.ToInt32(dgvTurnos.SelectedRows[0].Cells["IdAtencion"].Value);

            var confirm = MessageBox.Show(
                "¿Está seguro de que desea cancelar este turno?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                await API.Clients.AtencionApiClient.CancelarAsync(idAtencion, ApiClient.SesionActual?.Token);
                MessageBox.Show("Turno cancelado exitosamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarTurnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar el turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
