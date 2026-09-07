using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormRegistroPaciente : Form
    {
        public string DniRegistrado { get; private set; } = string.Empty;

        public FormRegistroPaciente()
        {
            InitializeComponent();
        }

        private void FormRegistroPaciente_Load(object sender, EventArgs e)
        {
            dtpFechaNac.MaxDate = DateTime.Today;
            dtpFechaNac.Value = new DateTime(2000, 1, 1);
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string dni = txtDni.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string direccion = txtDireccion.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // 1. Validar campos requeridos
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(dni) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(direccion) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Por favor, complete todos los campos obligatorios.";
                return;
            }

            // 2. Validar DNI (numérico de 7 u 8 dígitos)
            if (!Regex.IsMatch(dni, @"^\d{7,8}$"))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "El DNI debe tener entre 7 y 8 dígitos numéricos.";
                txtDni.Focus();
                return;
            }

            // 3. Validar Email
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "El formato de correo electrónico no es válido.";
                txtEmail.Focus();
                return;
            }

            // 4. Validar Contraseña
            if (password.Length < 4)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "La contraseña debe tener al menos 4 caracteres.";
                txtPassword.Focus();
                return;
            }

            if (password != confirmPassword)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Las contraseñas no coinciden. Por favor verifique.";
                txtConfirmPassword.Focus();
                return;
            }

            // 5. Preparar DTO
            var dto = new PacienteCreacionDTO
            {
                NombrePaciente = nombre,
                ApellidoPaciente = apellido,
                DniPaciente = dni,
                EmailPaciente = email,
                TelefonoPaciente = telefono,
                DireccionPaciente = direccion,
                FechaNacPaciente = dtpFechaNac.Value.ToString("dd/MM/yyyy"),
                Contrasena = password
            };

            btnRegistrar.Enabled = false;
            btnCancelar.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Registrando nuevo paciente...";

            var (exito, mensaje) = await ApiClient.RegistrarPacienteAsync(dto);

            btnRegistrar.Enabled = true;
            btnCancelar.Enabled = true;

            if (exito)
            {
                DniRegistrado = dni;
                MessageBox.Show(
                    $"¡Te has registrado con éxito!\n\nTu nombre de usuario para iniciar sesión es tu DNI: {dni}",
                    "Registro Exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = mensaje;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
