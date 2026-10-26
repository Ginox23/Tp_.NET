using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormCargarEspecialidad : Form
    {
        private List<EspecialidadDTO> _especialidades = new();
        private int _idEspecialidadSeleccionada = 0;

        public FormCargarEspecialidad()
        {
            InitializeComponent();
        }

        private async void FormCargarEspecialidad_Load(object sender, EventArgs e)
        {
            await CargarEspecialidadesAsync();
        }

        private async Task CargarEspecialidadesAsync()
        {
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Cargando especialidades...";

            try
            {
                var lista = await ApiClient.ObtenerEspecialidadesAsync();
                _especialidades = lista.ToList();

                dgvEspecialidades.DataSource = null;
                dgvEspecialidades.DataSource = _especialidades.Select(e => new
                {
                    e.IdEspecialidad,
                    Especialidad = e.NombreEspecialidad,
                    e.Description
                }).ToList();

                lblMensaje.ForeColor = Color.DarkGreen;
                lblMensaje.Text = $"Se cargaron {_especialidades.Count} especialidades.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Error al cargar: " + ex.Message;
            }
        }

        private void dgvEspecialidades_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEspecialidades.SelectedRows.Count == 0)
                return;

            var id = Convert.ToInt32(dgvEspecialidades.SelectedRows[0].Cells["IdEspecialidad"].Value);
            var esp = _especialidades.FirstOrDefault(x => x.IdEspecialidad == id);

            if (esp != null)
            {
                _idEspecialidadSeleccionada = esp.IdEspecialidad;
                txtNombre.Text = esp.NombreEspecialidad;
                txtDescripcion.Text = esp.Description;
                btnGuardar.Text = "✏️ Modificar";
                btnEliminar.Enabled = true;
                lblMensaje.ForeColor = Color.Black;
                lblMensaje.Text = $"Editando especialidad ID #{esp.IdEspecialidad}.";
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _idEspecialidadSeleccionada = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            btnGuardar.Text = "💾 Guardar";
            btnEliminar.Enabled = false;
            lblMensaje.ForeColor = Color.Black;
            lblMensaje.Text = "Modo nueva especialidad.";
            txtNombre.Focus();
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
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Guardando especialidad...";

            try
            {
                if (_idEspecialidadSeleccionada > 0)
                {
                    // Modificar
                    var dto = new EspecialidadDTO
                    {
                        IdEspecialidad = _idEspecialidadSeleccionada,
                        NombreEspecialidad = nombre,
                        Description = descripcion
                    };

                    var (exito, mensaje) = await ApiClient.ModificarEspecialidadAsync(_idEspecialidadSeleccionada, dto);
                    if (exito)
                    {
                        MessageBox.Show("¡Especialidad modificada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarEspecialidadesAsync();
                    }
                    else
                    {
                        lblMensaje.ForeColor = Color.Red;
                        lblMensaje.Text = mensaje;
                    }
                }
                else
                {
                    // Alta
                    var dto = new CreateEspecialidadDTO
                    {
                        NombreEspecialidad = nombre,
                        Description = descripcion
                    };

                    var (exito, mensaje) = await ApiClient.CrearEspecialidadAsync(dto);
                    if (exito)
                    {
                        MessageBox.Show("¡Especialidad creada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarEspecialidadesAsync();
                    }
                    else
                    {
                        lblMensaje.ForeColor = Color.Red;
                        lblMensaje.Text = mensaje;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idEspecialidadSeleccionada <= 0)
                return;

            var confirm = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la especialidad '{txtNombre.Text}'?",
                "Confirmación de baja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            btnEliminar.Enabled = false;
            try
            {
                var (exito, msg) = await ApiClient.EliminarEspecialidadAsync(_idEspecialidadSeleccionada);
                if (exito)
                {
                    MessageBox.Show("Especialidad eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    await CargarEspecialidadesAsync();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar la especialidad (puede tener médicos asociados): " + msg, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnEliminar.Enabled = true;
            }
        }
    }
}
