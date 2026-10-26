using API.Clients;
using DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormTurnosPaciente : Form
    {
        private List<TurnoDTO> _turnos = new();

        public FormTurnosPaciente()
        {
            InitializeComponent();
        }

        private async void FormTurnosPaciente_Load(object sender, EventArgs e)
        {
            await CargarTurnosAsync();
        }

        private async Task CargarTurnosAsync()
        {
            var sesion = ApiClient.SesionActual;
            if (sesion == null)
            {
                MessageBox.Show("No hay una sesión iniciada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            try
            {
                btnActualizar.Enabled = false;

                int idPaciente = sesion.IdUsuario;
                var turnos = await ApiClient.ObtenerTurnosPacienteAsync(idPaciente);

                _turnos = turnos
                    .OrderBy(t => t.FechaAtencion)
                    .ThenBy(t => t.HoraAtencion)
                    .ToList();

                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = _turnos.Select(t => new
                {
                    t.IdAtencion,
                    Fecha = t.FechaAtencion.ToString("dd/MM/yyyy"),
                    Hora = $"{t.HoraAtencion} hs",
                    Médico = t.NombreMedico,
                    Matrícula = t.NroMatricula,
                    Ingreso = $"#{t.NroIngresoAtencion}",
                    Estado = t.Estado
                }).ToList();

                if (dgvTurnos.Columns["IdAtencion"] != null)
                {
                    dgvTurnos.Columns["IdAtencion"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los turnos del paciente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnActualizar.Enabled = true;
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await CargarTurnosAsync();
        }

        private async void btnSolicitarTurno_Click(object sender, EventArgs e)
        {
            using (var form = new FormSolicitarTurno())
            {
                form.ShowDialog();
            }

            await CargarTurnosAsync();
        }

        private async void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione el turno que desea cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string estado = dgvTurnos.SelectedRows[0].Cells["Estado"].Value?.ToString() ?? string.Empty;

            if (estado.Equals("CANCELADA", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El turno seleccionado ya se encuentra cancelado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("El turno ya fue confirmado por el médico y no puede cancelarse desde este panel.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idAtencion = Convert.ToInt32(dgvTurnos.SelectedRows[0].Cells["IdAtencion"].Value);

            var confirm = MessageBox.Show(
                "¿Está seguro de que desea cancelar este turno médico?",
                "Confirmar Cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                btnCancelarTurno.Enabled = false;
                await AtencionApiClient.CancelarAsync(idAtencion, ApiClient.SesionActual?.Token);
                MessageBox.Show("El turno fue cancelado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarTurnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar el turno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCancelarTurno.Enabled = true;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvTurnos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTurnos.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null && e.CellStyle != null)
            {
                string estado = e.Value.ToString() ?? string.Empty;
                if (estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(dgvTurnos.Font, FontStyle.Bold);
                }
                else if (estado.Equals("CANCELADA", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvTurnos.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.DarkGoldenrod;
                    e.CellStyle.Font = new Font(dgvTurnos.Font, FontStyle.Bold);
                }
            }
        }
    }
}
