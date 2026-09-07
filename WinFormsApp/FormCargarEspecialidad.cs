using System;
using System.Drawing;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormCargarEspecialidad : Form
    {
        public FormCargarEspecialidad()
        {
            InitializeComponent();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Ingrese el nombre de la especialidad.";
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Ingrese una descripción para la especialidad.";
                txtDescripcion.Focus();
                return;
            }

            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Guardando especialidad...";

            var dto = new CreateEspecialidadDTO
            {
                NombreEspecialidad = nombre,
                Description = descripcion
            };

            var (exito, mensaje) = await ApiClient.CrearEspecialidadAsync(dto);

            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            if (exito)
            {
                MessageBox.Show("¡Especialidad creada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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