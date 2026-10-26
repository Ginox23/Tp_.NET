using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormCargarMedico : Form
    {
        private List<MedicoDTO> _medicos = new();
        private List<EspecialidadDTO> _especialidades = new();
        private string? _matriculaSeleccionada = null;

        public FormCargarMedico()
        {
            InitializeComponent();
        }

        private async void FormCargarMedico_Load(object sender, EventArgs e)
        {
            await CargarEspecialidadesComboAsync();
            await CargarMedicosGridAsync();
        }

        private async Task CargarEspecialidadesComboAsync()
        {
            try
            {
                var lista = await ApiClient.ObtenerEspecialidadesAsync();
                _especialidades = lista.ToList();

                cmbEspecialidad.DataSource = null;
                cmbEspecialidad.DisplayMember = "NombreEspecialidad";
                cmbEspecialidad.ValueMember = "IdEspecialidad";
                cmbEspecialidad.DataSource = _especialidades;
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Error al cargar especialidades: " + ex.Message;
            }
        }

        private async Task CargarMedicosGridAsync()
        {
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Cargando médicos...";

            try
            {
                var lista = await ApiClient.ObtenerTodosLosMedicosAsync();
                _medicos = lista.ToList();

                dgvMedicos.DataSource = null;
                dgvMedicos.DataSource = _medicos.Select(m => new
                {
                    Matrícula = m.NroMatricula,
                    Nombre = $"{m.NombreMedico} {m.ApellidoMedico}",
                    Especialidad = m.NombreEspecialidad,
                    Teléfono = m.TelefonoMedico
                }).ToList();

                lblMensaje.ForeColor = Color.DarkGreen;
                lblMensaje.Text = $"Se cargaron {_medicos.Count} médicos.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Error al cargar médicos: " + ex.Message;
            }
        }

        private void dgvMedicos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicos.SelectedRows.Count == 0)
                return;

            var matricula = dgvMedicos.SelectedRows[0].Cells["Matrícula"].Value?.ToString();
            var med = _medicos.FirstOrDefault(m => m.NroMatricula == matricula);

            if (med != null)
            {
                _matriculaSeleccionada = med.NroMatricula;
                txtMatricula.Text = med.NroMatricula;
                txtMatricula.Enabled = false; // Matrícula no editable
                txtNombre.Text = med.NombreMedico;
                txtApellido.Text = med.ApellidoMedico;
                txtTelefono.Text = med.TelefonoMedico;
                cmbEspecialidad.SelectedValue = med.IdEspecialidad;

                btnGuardar.Text = "✏️ Modificar";
                btnEliminar.Enabled = true;
                lblMensaje.ForeColor = Color.Black;
                lblMensaje.Text = $"Editando médico Matrícula {med.NroMatricula}.";
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _matriculaSeleccionada = null;
            txtMatricula.Clear();
            txtMatricula.Enabled = true;
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            if (cmbEspecialidad.Items.Count > 0)
                cmbEspecialidad.SelectedIndex = 0;
            btnGuardar.Text = "💾 Guardar";
            btnEliminar.Enabled = false;
            lblMensaje.ForeColor = Color.Black;
            lblMensaje.Text = "Modo nuevo médico.";
            txtMatricula.Focus();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(matricula))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Ingrese el número de matrícula.";
                txtMatricula.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Ingrese nombre y apellido del médico.";
                return;
            }

            if (string.IsNullOrWhiteSpace(telefono))
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Ingrese un teléfono de contacto.";
                txtTelefono.Focus();
                return;
            }

            if (cmbEspecialidad.SelectedValue == null)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Seleccione una especialidad.";
                return;
            }

            int idEspecialidad = (int)cmbEspecialidad.SelectedValue;

            btnGuardar.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Guardando médico...";

            try
            {
                if (!string.IsNullOrWhiteSpace(_matriculaSeleccionada))
                {
                    // Modificar existente
                    var dto = new MedicoDTO
                    {
                        NroMatricula = _matriculaSeleccionada,
                        NombreMedico = nombre,
                        ApellidoMedico = apellido,
                        TelefonoMedico = telefono,
                        IdEspecialidad = idEspecialidad,
                        Especialidad = _especialidades.FirstOrDefault(esp => esp.IdEspecialidad == idEspecialidad)
                    };

                    var (exito, mensaje) = await ApiClient.ModificarMedicoAsync(_matriculaSeleccionada, dto);
                    if (exito)
                    {
                        MessageBox.Show("Médico modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarMedicosGridAsync();
                    }
                    else
                    {
                        lblMensaje.ForeColor = Color.Red;
                        lblMensaje.Text = mensaje;
                    }
                }
                else
                {
                    // Alta nueva
                    var dto = new CreateMedicoDTO
                    {
                        NroMatricula = matricula,
                        NombreMedico = nombre,
                        ApellidoMedico = apellido,
                        TelefonoMedico = telefono,
                        IdEspecialidad = idEspecialidad
                    };

                    var (exito, mensaje) = await ApiClient.CrearMedicoAsync(dto);
                    if (exito)
                    {
                        MessageBox.Show("¡Médico creado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarMedicosGridAsync();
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
            if (string.IsNullOrWhiteSpace(_matriculaSeleccionada))
                return;

            var confirm = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al médico '{txtNombre.Text} {txtApellido.Text}' (Mat: {_matriculaSeleccionada})?",
                "Confirmación de baja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            btnEliminar.Enabled = false;
            try
            {
                var (exito, msg) = await ApiClient.EliminarMedicoAsync(_matriculaSeleccionada);
                if (exito)
                {
                    MessageBox.Show("Médico eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    await CargarMedicosGridAsync();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el médico (puede tener turnos asociados): " + msg, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
