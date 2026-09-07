using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormCargarMedico : Form
    {
        public FormCargarMedico()
        {
            InitializeComponent();
        }

        private async void FormCargarMedico_Load(object sender, EventArgs e)
        {
            await CargarEspecialidadesAsync();
        }

        private async Task CargarEspecialidadesAsync()
        {
            var especialidades = await ApiClient.ObtenerEspecialidadesAsync();

            if (especialidades != null && especialidades.Count > 0)
            {
                cmbEspecialidad.DisplayMember = "NombreEspecialidad";
                cmbEspecialidad.ValueMember = "IdEspecialidad";
                cmbEspecialidad.DataSource = especialidades;
                cmbEspecialidad.SelectedIndex = -1;
            }
            else
            {
                lblMensaje.ForeColor = Color.OrangeRed;
                lblMensaje.Text = "No hay especialidades cargadas. Cree una primero.";
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string matricula = txtMatricula.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(matricula) ||
                string.IsNullOrWhiteSpace(telefono))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Por favor, complete todos los campos de texto.";
                return;
            }

            if (!Regex.IsMatch(matricula, @"^MAT-\d{4}$"))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "La matrícula debe tener formato MAT-XXXX (ej: MAT-1234).";
                txtMatricula.Focus();
                return;
            }

            if (cmbEspecialidad.SelectedValue == null || !int.TryParse(cmbEspecialidad.SelectedValue.ToString(), out int idEspecialidad))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Debe seleccionar una especialidad.";
                cmbEspecialidad.Focus();
                return;
            }

            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Guardando médico...";

            var dto = new CreateMedicoDTO
            {
                NombreMedico = nombre,
                ApellidoMedico = apellido,
                NroMatricula = matricula,
                TelefonoMedico = telefono,
                IdEspecialidad = idEspecialidad
            };

            var (exito, mensaje) = await ApiClient.CrearMedicoAsync(dto);

            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;

            if (exito)
            {
                MessageBox.Show("¡Médico creado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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