using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        // Método agregado para resolver la referencia del Designer
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Por favor, ingrese usuario y contraseña.";
                return;
            }

            btnLogin.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Conectando...";

            var (exito, mensaje) = await ApiClient.LoginAsync(usuario, password);

            btnLogin.Enabled = true;

            if (exito)
            {
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = $"¡Bienvenido {ApiClient.SesionActual?.NombreCompleto}!";

                // Abrir FormMain y ocultar el Login actual
                FormMain mainForm = new FormMain();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = mensaje;
            }
        }
    }
}