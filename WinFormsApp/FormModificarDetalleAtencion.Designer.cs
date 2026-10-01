
namespace WinFormsApp
{
    partial class FormModificarDetalleAtencion
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;
        private Label lblDescripcion;
        private Label lblCantidad;
        private Label lblPrecioUnitario;

        private TextBox txtDescripcion;
        private TextBox txtCantidad;
        private TextBox txtPrecioUnitario;

        private Button btnGuardar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblDescripcion = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();

            txtDescripcion = new TextBox();
            txtCantidad = new TextBox();
            txtPrecioUnitario = new TextBox();

            btnGuardar = new Button();
            btnCancelar = new Button();

            SuspendLayout();

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold);

            lblTitulo.Location = new Point(30, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(210, 30);
            lblTitulo.Text = "Modificar Detalle";

            // lblDescripcion
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(30, 85);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(75, 15);
            lblDescripcion.Text = "Descripción:";

            // txtDescripcion
            txtDescripcion.Location = new Point(30, 105);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(340, 23);

            // lblCantidad
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(30, 145);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(60, 15);
            lblCantidad.Text = "Cantidad:";

            // txtCantidad
            txtCantidad.Location = new Point(30, 165);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(120, 23);

            // lblPrecioUnitario
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(30, 205);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(105, 15);
            lblPrecioUnitario.Text = "Precio unitario:";

            // txtPrecioUnitario
            txtPrecioUnitario.Location = new Point(30, 225);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(120, 23);

            // btnGuardar
            btnGuardar.Location = new Point(180, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 35);
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;

            // btnCancelar
            btnCancelar.Location = new Point(290, 280);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;

            // FormModificarDetalleAtencion
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(430, 350);

            Controls.Add(lblTitulo);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblCantidad);
            Controls.Add(txtCantidad);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);

            Name = "FormModificarDetalleAtencion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar Detalle de Atención";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}

