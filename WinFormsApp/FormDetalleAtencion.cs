using API.Clients;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormDetalleAtencion : Form
    {
        private List<TurnoDTO> atenciones = new List<TurnoDTO>();
        private List<DetalleAtencionDTO> detallesActuales = new List<DetalleAtencionDTO>();
        private int? _idAtencionInicial;

        public FormDetalleAtencion(int? idAtencionInicial = null)
        {
            InitializeComponent();
            _idAtencionInicial = idAtencionInicial;

            Load += FormDetalleAtencion_Load;
            cmbAtenciones.SelectedIndexChanged += CmbAtenciones_SelectedIndexChanged;
            btnCerrar.Click += BtnCerrar_Click;
            btnAgregar.Click += BtnAgregar_Click;
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
        }

        private async void FormDetalleAtencion_Load(
            object? sender,
            EventArgs e)
        {
            await CargarAtencionesAsync();
        }

        private async Task CargarAtencionesAsync()
        {
            try
            {
                var sesion = ApiClient.SesionActual;
                var token = sesion?.Token;

                if (string.IsNullOrWhiteSpace(token))
                {
                    MessageBox.Show(
                        "No hay una sesión iniciada.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                IEnumerable<TurnoDTO> resultado;

                if (sesion != null && sesion.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    resultado = await AtencionApiClient.GetAllAsync(token);
                }
                else
                {
                    string matricula = sesion?.IdentificadorEspecifico ?? string.Empty;
                    resultado = await AtencionApiClient.GetByMedicoAsync(matricula, token);
                }

                atenciones = resultado.ToList();

                cmbAtenciones.DataSource = null;
                cmbAtenciones.DataSource = atenciones;

                cmbAtenciones.DisplayMember = "IdAtencion";
                cmbAtenciones.ValueMember = "IdAtencion";

                if (_idAtencionInicial.HasValue && atenciones.Any(a => a.IdAtencion == _idAtencionInicial.Value))
                {
                    cmbAtenciones.SelectedValue = _idAtencionInicial.Value;
                }
                else if (atenciones.Count > 0)
                {
                    cmbAtenciones.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al cargar las atenciones",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void CmbAtenciones_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (cmbAtenciones.SelectedItem is TurnoDTO atencion)
            {
                MostrarDatosAtencion(atencion);

                await CargarDetallesAsync(atencion.IdAtencion);
            }
        }

        private void MostrarDatosAtencion(TurnoDTO atencion)
        {
            lblPaciente.Text =
                $"Paciente: {atencion.NombrePaciente} {atencion.ApellidoPaciente}";

            lblMedico.Text =
                $"Médico: {atencion.NombreMedico}";

            lblFecha.Text =
                $"Fecha: {atencion.FechaAtencion:dd/MM/yyyy} {atencion.HoraAtencion}";

            lblEstado.Text =
                $"Estado: {atencion.Estado}";
        }

        private async Task CargarDetallesAsync(int idAtencion)
        {
            try
            {
                var token = ApiClient.SesionActual?.Token;

                if (string.IsNullOrWhiteSpace(token))
                {
                    MessageBox.Show(
                        "No hay una sesión iniciada.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var resultado =
                    await DetalleAtencionApiClient.GetByAtencionAsync(
                        idAtencion,
                        token);

                detallesActuales = resultado.ToList();

                dgvDetalles.DataSource = null;
                dgvDetalles.DataSource = detallesActuales;

                // Ocultamos el ID porque es un dato interno.
                if (dgvDetalles.Columns["IdDetalleAtencion"] != null)
                {
                    dgvDetalles.Columns["IdDetalleAtencion"].Visible = false;
                }

                // Configuramos los nombres de las columnas.
                if (dgvDetalles.Columns["Descripcion"] != null)
                {
                    dgvDetalles.Columns["Descripcion"].HeaderText =
                        "Descripción";
                }

                if (dgvDetalles.Columns["Cantidad"] != null)
                {
                    dgvDetalles.Columns["Cantidad"].HeaderText =
                        "Cantidad";
                }

                if (dgvDetalles.Columns["PrecioUnitario"] != null)
                {
                    dgvDetalles.Columns["PrecioUnitario"].HeaderText =
                        "Precio Unitario";
                }

                if (dgvDetalles.Columns["Subtotal"] != null)
                {
                    dgvDetalles.Columns["Subtotal"].HeaderText =
                        "Subtotal";
                }

                lblTotal.Text =
                    $"Total: ${detallesActuales.Sum(d => d.Subtotal):N2}";
            }
            catch (Exception ex)
            {
                dgvDetalles.DataSource = null;
                detallesActuales.Clear();

                lblTotal.Text = "Total: $0,00";

                MessageBox.Show(
                    ex.Message,
                    "Error al cargar los detalles",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCerrar_Click(
            object? sender,
            EventArgs e)
        {
            Close();
        }

        private async void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (cmbAtenciones.SelectedItem is not TurnoDTO atencion)
            {
                MessageBox.Show(
                    "Seleccione una atención.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var form =
                new FormAgregarDetalleAtencion(atencion.IdAtencion);

            var resultado = form.ShowDialog(this);

            if (resultado == DialogResult.OK)
            {
                await CargarDetallesAsync(atencion.IdAtencion);
            }
        }

        private async void BtnModificar_Click(object? sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione un detalle para modificar.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvDetalles.CurrentRow.DataBoundItem
                is not DetalleAtencionDTO detalle)
            {
                MessageBox.Show(
                    "No se pudo obtener el detalle seleccionado.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using var form = new FormModificarDetalleAtencion(
                detalle.IdDetalleAtencion,
                detalle.Descripcion,
                detalle.Cantidad,
                detalle.PrecioUnitario);

            var resultado = form.ShowDialog(this);

            if (resultado == DialogResult.OK &&
                cmbAtenciones.SelectedItem is TurnoDTO atencion)
            {
                await CargarDetallesAsync(atencion.IdAtencion);
            }
        }

        private async void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione un detalle para eliminar.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvDetalles.CurrentRow.DataBoundItem
                is not DetalleAtencionDTO detalle)
            {
                MessageBox.Show(
                    "No se pudo obtener el detalle seleccionado.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar el detalle \"{detalle.Descripcion}\"?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var token = ApiClient.SesionActual?.Token;

                if (string.IsNullOrWhiteSpace(token))
                {
                    MessageBox.Show(
                        "No hay una sesión iniciada.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                await DetalleAtencionApiClient.DeleteAsync(
                    detalle.IdDetalleAtencion,
                    token);

                MessageBox.Show(
                    "El detalle fue eliminado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (cmbAtenciones.SelectedItem is TurnoDTO atencion)
                {
                    await CargarDetallesAsync(atencion.IdAtencion);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al eliminar el detalle",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
