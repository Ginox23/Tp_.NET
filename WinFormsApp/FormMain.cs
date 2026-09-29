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
                btnVerTurnosMedico.Visible = false;
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionAdmin.Visible = false;
                btnCerrarSesion.Location = new Point(230, 160);
            }
            else if (sesion.Rol.Equals("MEDICO", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = false;
                btnVerTurnosMedico.Visible = true;
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionAdmin.Visible = false;
                btnCerrarSesion.Location = new Point(230, 160);
            }
            else if (sesion.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = false;
                btnVerTurnosMedico.Visible = false;
                btnCargarMedico.Visible = true;
                btnCargarEspecialidad.Visible = true;
                btnGestionAdmin.Visible = true;
                btnCerrarSesion.Location = new Point(230, 260);
            }
            else
            {
                btnSacarTurno.Visible = false;
                btnVerTurnosMedico.Visible = false;
                btnCargarMedico.Visible = false;
                btnCargarEspecialidad.Visible = false;
                btnGestionAdmin.Visible = false;
                btnCerrarSesion.Location = new Point(230, 110);
            }
        }

        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            ApiClient.CerrarSesion();
            this.Close();
        }

        private void btnSacarTurno_Click(object sender, EventArgs e)
        {
            FormSolicitarTurno form = new FormSolicitarTurno();
            form.ShowDialog();
        }

        private void btnCargarMedico_Click(object sender, EventArgs e)
        {
            using (FormCargarMedico form = new FormCargarMedico())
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
        private void btnVerTurnosMedico_Click(object sender, EventArgs e)
        {

            using (var form = new FormTurnosMedico())
            {
                form.ShowDialog();
            }
        }
    }
}