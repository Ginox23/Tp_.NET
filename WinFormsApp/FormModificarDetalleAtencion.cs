using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using API.Clients;
using DTOs;
using System;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormModificarDetalleAtencion : Form
    {
        private readonly int idDetalleAtencion;

        public FormModificarDetalleAtencion(
            int idDetalleAtencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario)
        {
            InitializeComponent();

            this.idDetalleAtencion = idDetalleAtencion;

            txtDescripcion.Text = descripcion;
            txtCantidad.Text = cantidad.ToString();
            txtPrecioUnitario.Text = precioUnitario.ToString("0.00");

            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += BtnCancelar_Click;
        }

        private async void BtnGuardar_Click(
            object? sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show(
                    "Ingrese una descripción.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDescripcion.Focus();
                return;
            }

            if (!int.TryParse(
                    txtCantidad.Text,
                    out int cantidad) ||
                cantidad <= 0)
            {
                MessageBox.Show(
                    "La cantidad debe ser un número mayor que 0.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCantidad.Focus();
                return;
            }

            if (!decimal.TryParse(
                    txtPrecioUnitario.Text,
                    out decimal precioUnitario) ||
                precioUnitario < 0)
            {
                MessageBox.Show(
                    "El precio unitario debe ser un número válido.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrecioUnitario.Focus();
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

                var dto = new DetalleAtencionDTO
                {
                    IdDetalleAtencion = idDetalleAtencion,
                    Descripcion = txtDescripcion.Text.Trim(),
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario
                };

                await DetalleAtencionApiClient.UpdateAsync(
                    idDetalleAtencion,
                    dto,
                    token);

                MessageBox.Show(
                    "El detalle fue actualizado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al modificar el detalle",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

