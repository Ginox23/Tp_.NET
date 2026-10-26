using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormGestionPacientes : Form
    {
        private List<PacienteDTO> _pacientes = new();
        private int _idPacienteSeleccionado = 0;
        private string _fechaAltaOriginal = string.Empty;

        public FormGestionPacientes()
        {
            InitializeComponent();
        }

        private async void FormGestionPacientes_Load(object sender, EventArgs e)
        {
            await CargarPacientesAsync();
        }

        private async Task CargarPacientesAsync(string? filtro = null)
        {
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Cargando pacientes...";
            btnBuscar.Enabled = false;
            btnRecargar.Enabled = false;

            try
            {
                var lista = await ApiClient.ObtenerTodosLosPacientesAsync();

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    lista = lista.Where(p =>
                        (p.DniPaciente ?? "").Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                        (p.NombrePaciente ?? "").Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                        (p.ApellidoPaciente ?? "").Contains(filtro, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                _pacientes = lista;
                dgvPacientes.DataSource = null;
                dgvPacientes.DataSource = _pacientes.Select(p => new
                {
                    p.IdPaciente,
                    p.DniPaciente,
                    p.NombrePaciente,
                    p.ApellidoPaciente,
                    p.EmailPaciente,
                    p.TelefonoPaciente,
                    p.DireccionPaciente,
                    p.FechaNacPaciente
                }).ToList();

                lblMensaje.ForeColor = Color.DarkGreen;
                lblMensaje.Text = $"Se cargaron {_pacientes.Count} pacientes.";
            }
            catch (Exception ex)
            {
                lblMensaje.ForeColor = Color.Red;
                lblMensaje.Text = "Error: " + ex.Message;
            }
            finally
            {
                btnBuscar.Enabled = true;
                btnRecargar.Enabled = true;
            }
        }

        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count == 0)
                return;

            var id = Convert.ToInt32(dgvPacientes.SelectedRows[0].Cells["IdPaciente"].Value);
            var pac = _pacientes.FirstOrDefault(p => p.IdPaciente == id);

            if (pac != null)
            {
                _idPacienteSeleccionado = pac.IdPaciente;
                txtDni.Text = pac.DniPaciente;
                txtDni.Enabled = false; // El DNI no se modifica una vez registrado
                txtNombre.Text = pac.NombrePaciente;
                txtApellido.Text = pac.ApellidoPaciente;
                txtEmail.Text = pac.EmailPaciente;
                txtTelefono.Text = pac.TelefonoPaciente;
                txtDireccion.Text = pac.DireccionPaciente;
                if (DateTime.TryParse(pac.FechaNacPaciente, out var fn))
                    dtpFechaNac.Value = fn;
                _fechaAltaOriginal = pac.FechaAltaPaciente;

                btnGuardar.Text = "✏️ Modificar";
                btnEliminar.Enabled = true;
                lblMensaje.ForeColor = Color.Black;
                lblMensaje.Text = $"Editando paciente ID #{_idPacienteSeleccionado}.";
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            _idPacienteSeleccionado = 0;
            _fechaAltaOriginal = string.Empty;
            txtDni.Clear();
            txtDni.Enabled = true;
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            dtpFechaNac.Value = new DateTime(1990, 1, 1);
            btnGuardar.Text = "💾 Guardar";
            btnEliminar.Enabled = false;
            lblMensaje.ForeColor = Color.Black;
            lblMensaje.Text = "Modo nuevo paciente.";
            txtDni.Focus();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (string.IsNullOrWhiteSpace(dni) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("DNI, Nombre y Apellido son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Email y Teléfono son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGuardar.Enabled = false;
            lblMensaje.ForeColor = Color.Blue;
            lblMensaje.Text = "Guardando...";

            try
            {
                if (_idPacienteSeleccionado > 0)
                {
                    // Modificar existente
                    var dto = new PacienteDTO
                    {
                        IdPaciente = _idPacienteSeleccionado,
                        DniPaciente = dni,
                        NombrePaciente = nombre,
                        ApellidoPaciente = apellido,
                        EmailPaciente = email,
                        TelefonoPaciente = telefono,
                        DireccionPaciente = direccion,
                        FechaNacPaciente = dtpFechaNac.Value.ToString("yyyy-MM-dd"),
                        FechaAltaPaciente = string.IsNullOrWhiteSpace(_fechaAltaOriginal) ? DateTime.Now.ToString("yyyy-MM-dd") : _fechaAltaOriginal
                    };

                    var (exito, msg) = await ApiClient.ModificarPacienteAsync(dto);
                    if (exito)
                    {
                        MessageBox.Show("Paciente actualizado con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarPacientesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Error al actualizar: " + msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Alta nueva
                    var dto = new PacienteCreacionDTO
                    {
                        DniPaciente = dni,
                        NombrePaciente = nombre,
                        ApellidoPaciente = apellido,
                        EmailPaciente = email,
                        TelefonoPaciente = telefono,
                        DireccionPaciente = direccion,
                        FechaNacPaciente = dtpFechaNac.Value.ToString("yyyy-MM-dd"),
                        Contrasena = "123456"
                    };

                    var (exito, msg) = await ApiClient.RegistrarPacienteAsync(dto);
                    if (exito)
                    {
                        MessageBox.Show("Paciente creado con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        await CargarPacientesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Error al registrar: " + msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idPacienteSeleccionado <= 0)
                return;

            var confirm = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al paciente '{txtNombre.Text} {txtApellido.Text}'?",
                "Confirmación de baja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            btnEliminar.Enabled = false;
            try
            {
                var (exito, msg) = await ApiClient.EliminarPacienteAsync(_idPacienteSeleccionado);
                if (exito)
                {
                    MessageBox.Show("Paciente eliminado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    await CargarPacientesAsync();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el paciente (puede tener turnos asociados): " + msg, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await CargarPacientesAsync(txtBuscar.Text.Trim());
        }

        private async void btnRecargar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            await CargarPacientesAsync();
        }
    }
}
