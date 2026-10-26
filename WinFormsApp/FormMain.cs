using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            var sesion = ApiClient.SesionActual;

            if (sesion == null)
            {
                MessageBox.Show("No hay una sesión activa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Datos de bienvenida
            lblBienvenida.Text = $"Bienvenido/a, {sesion.NombreCompleto}";
            lblRolInfo.Text = $"Rol: {sesion.Rol} | Identificador: {sesion.IdentificadorEspecifico ?? "N/A"}";

            // Control visual basado en roles
            if (sesion.Rol.Equals("PACIENTE", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = true;
                btnMisTurnosPaciente.Visible = true;
                btnVerTurnosMedico.Visible = false;
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionPacientes.Visible = false;
                btnGestionAdmin.Visible = false;
                btnReporteTurnos.Visible = false;
                btnReporteLiquidacion.Visible = false;
            }
            else if (sesion.Rol.Equals("MEDICO", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = false;
                btnMisTurnosPaciente.Visible = false;
                btnVerTurnosMedico.Visible = true;
                btnVerTurnosMedico.Text = "🩺 Mis Turnos y Prestaciones (Maestro-Detalle)";
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionPacientes.Visible = false;
                btnGestionAdmin.Visible = false;
                btnReporteTurnos.Visible = false;
                btnReporteLiquidacion.Visible = true;
            }
            else if (sesion.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = false;
                btnMisTurnosPaciente.Visible = false;
                btnVerTurnosMedico.Visible = true;
                btnVerTurnosMedico.Text = "📋 Todos los Turnos y Prestaciones";
                btnCargarMedico.Visible = true;
                btnCargarEspecialidad.Visible = true;
                btnGestionPacientes.Visible = true;
                btnGestionAdmin.Visible = true;
                btnReporteTurnos.Visible = true;
                btnReporteLiquidacion.Visible = true;
            }
            else
            {
                btnSacarTurno.Visible = false;
                btnMisTurnosPaciente.Visible = false;
                btnVerTurnosMedico.Visible = false;
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionPacientes.Visible = false;
                btnGestionAdmin.Visible = false;
                btnReporteTurnos.Visible = false;
                btnReporteLiquidacion.Visible = false;
            }
        }

        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            ApiClient.CerrarSesion();
            this.Close();
        }

        private void btnSacarTurno_Click(object sender, EventArgs e)
        {
            using (FormSolicitarTurno form = new FormSolicitarTurno())
            {
                form.ShowDialog();
            }
        }

        private void btnMisTurnosPaciente_Click(object sender, EventArgs e)
        {
            using (var form = new FormTurnosPaciente())
            {
                form.ShowDialog();
            }
        }

        private void btnVerTurnosMedico_Click(object sender, EventArgs e)
        {
            using (var form = new FormTurnosMedico())
            {
                form.ShowDialog();
            }
        }

        private void btnCargarEspecialidad_Click(object sender, EventArgs e)
        {
            using (FormCargarEspecialidad form = new FormCargarEspecialidad())
            {
                form.ShowDialog();
            }
        }

        private void btnCargarMedico_Click(object sender, EventArgs e)
        {
            using (FormCargarMedico form = new FormCargarMedico())
            {
                form.ShowDialog();
            }
        }

        private void btnGestionPacientes_Click(object sender, EventArgs e)
        {
            using (FormGestionPacientes form = new FormGestionPacientes())
            {
                form.ShowDialog();
            }
        }

        private void btnGestionAdmin_Click(object sender, EventArgs e)
        {
            using (FormGestionAdmin form = new FormGestionAdmin())
            {
                form.ShowDialog();
                if (ApiClient.SesionActual == null)
                {
                    this.Close();
                }
            }
        }

        private void btnReporteTurnos_Click(object sender, EventArgs e)
        {
            using (FormReporteTurnos form = new FormReporteTurnos())
            {
                form.ShowDialog();
            }
        }

        private void btnReporteLiquidacion_Click(object sender, EventArgs e)
        {
            using (FormReporteLiquidacion form = new FormReporteLiquidacion())
            {
                form.ShowDialog();
            }
        }
    }
}
