namespace WinFormsApp
{
    partial class FormDetalleAtencion
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;
        private Label lblAtencion;
        private ComboBox cmbAtenciones;

        private Label lblPaciente;
        private Label lblMedico;
        private Label lblFecha;
        private Label lblEstado;

        private DataGridView dgvDetalles;

        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnCerrar;

        private Label lblTotal;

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
            lblAtencion = new Label();
            cmbAtenciones = new ComboBox();

            lblPaciente = new Label();
            lblMedico = new Label();
            lblFecha = new Label();
            lblEstado = new Label();

            dgvDetalles = new DataGridView();

            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnCerrar = new Button();

            lblTotal = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();

            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold);

            lblTitulo.Location = new Point(30, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(230, 30);
            lblTitulo.Text = "Detalle de Atención";

            // 
            // lblAtencion
            // 
            lblAtencion.AutoSize = true;
            lblAtencion.Location = new Point(30, 80);
            lblAtencion.Name = "lblAtencion";
            lblAtencion.Size = new Size(60, 15);
            lblAtencion.Text = "Atención:";

            // 
            // cmbAtenciones
            // 
            cmbAtenciones.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbAtenciones.Location = new Point(100, 76);
            cmbAtenciones.Name = "cmbAtenciones";
            cmbAtenciones.Size = new Size(300, 23);

            // 
            // lblPaciente
            // 
            lblPaciente.AutoSize = true;
            lblPaciente.Location = new Point(30, 120);
            lblPaciente.Name = "lblPaciente";
            lblPaciente.Size = new Size(90, 15);
            lblPaciente.Text = "Paciente: -";

            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(30, 150);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(90, 15);
            lblMedico.Text = "Médico: -";

            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(30, 180);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(90, 15);
            lblFecha.Text = "Fecha: -";

            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(30, 210);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(100, 15);
            lblEstado.Text = "Estado: -";

            // 
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalles.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgvDetalles.Location = new Point(30, 250);
            dgvDetalles.MultiSelect = false;
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDetalles.Size = new Size(700, 250);

            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            lblTotal.Location = new Point(500, 515);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(130, 20);
            lblTotal.Text = "Total: $0,00";

            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(30, 550);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 35);
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;

            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(140, 550);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 35);
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;

            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(250, 550);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 35);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;

            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(630, 550);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 35);
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;

            // 
            // FormDetalleAtencion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(760, 620);

            Controls.Add(lblTitulo);
            Controls.Add(lblAtencion);
            Controls.Add(cmbAtenciones);

            Controls.Add(lblPaciente);
            Controls.Add(lblMedico);
            Controls.Add(lblFecha);
            Controls.Add(lblEstado);

            Controls.Add(dgvDetalles);
            Controls.Add(lblTotal);

            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCerrar);

            Name = "FormDetalleAtencion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Detalle de Atención";

            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}