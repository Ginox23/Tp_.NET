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
                txtPassword.Clear();
                lblMensaje.Text = string.Empty;

                this.Hide();

                using (FormMain mainForm = new FormMain())
                {
                    mainForm.ShowDialog();
                }

                // Al volver de FormMain:
                if (ApiClient.SesionActual == null)
                {
                    // Se cerró sesión intencionalmente: volvemos a mostrar la pantalla de login
                    this.Show();
                    txtPassword.Focus();
                }
                else
                {
                    // Se cerró FormMain mediante la cruz de Windows (X): cerramos la app por completo
                    this.Close();
                }
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = mensaje;
            }
        }

        private void lnkRegistrarse_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var formRegistro = new FormRegistroPaciente();
            if (formRegistro.ShowDialog() == DialogResult.OK)
            {
                txtUsuario.Text = formRegistro.DniRegistrado;
                txtPassword.Clear();
                txtPassword.Focus();
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Registro exitoso. Ingrese su contraseña para iniciar sesión.";
            }
        }
    }
}
