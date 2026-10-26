namespace WinFormsApp
{
    partial class FormTurnosMedico
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private DataGridView dgvTurnos;
        private Button btnDetalles;
        private Button btnConfirmar;
        private Button btnCancelar;
        private Button btnActualizar;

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
            dgvTurnos = new DataGridView();
            btnDetalles = new Button();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            btnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(330, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "🩺 Turnos y Atenciones";
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.Location = new Point(810, 20);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 35);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "🔄 Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // dgvTurnos
            // 
            dgvTurnos.AllowUserToAddRows = false;
            dgvTurnos.AllowUserToDeleteRows = false;
            dgvTurnos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Location = new Point(20, 65);
            dgvTurnos.MultiSelect = false;
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersVisible = false;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(900, 370);
            dgvTurnos.TabIndex = 1;
            // 
            // btnDetalles
            // 
            btnDetalles.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDetalles.BackColor = Color.FromArgb(13, 110, 253);
            btnDetalles.FlatStyle = FlatStyle.Flat;
            btnDetalles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDetalles.ForeColor = Color.White;
            btnDetalles.Location = new Point(20, 450);
            btnDetalles.Name = "btnDetalles";
            btnDetalles.Size = new Size(310, 40);
            btnDetalles.TabIndex = 2;
            btnDetalles.Text = "🩺 Prestaciones (DetalleAtencion Maestro-Detalle)";
            btnDetalles.UseVisualStyleBackColor = false;
            btnDetalles.Click += btnDetalles_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirmar.BackColor = Color.FromArgb(25, 135, 84);
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Location = new Point(660, 450);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(125, 40);
            btnConfirmar.TabIndex = 3;
            btnConfirmar.Text = "✓ Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancelar.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(795, 450);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(125, 40);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "✗ Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormTurnosMedico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 505);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnDetalles);
            Controls.Add(btnActualizar);
            Controls.Add(dgvTurnos);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(800, 480);
            Name = "FormTurnosMedico";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Turnos y Prestaciones";
            Load += FormTurnosMedico_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
