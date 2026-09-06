using System;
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
            }
            else if (sesion.Rol.Equals("MEDICO", StringComparison.OrdinalIgnoreCase))
            {
                btnSacarTurno.Visible = false;
                btnVerTurnosMedico.Visible = true;
            }
            else
            {
                // Para roles administrativos u otros
                btnSacarTurno.Visible = false;
                btnVerTurnosMedico.Visible = false;
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarSesion_Click_1(object sender, EventArgs e)
        {
            ApiClient.CerrarSesion();

            // Reabrir pantalla de Login y cerrar el Main
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }

        private void btnSacarTurno_Click(object sender, EventArgs e)
        {
            FormSolicitarTurno form = new FormSolicitarTurno();
            form.ShowDialog();
        }
    }
}