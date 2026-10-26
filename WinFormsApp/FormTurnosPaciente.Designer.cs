namespace WinFormsApp
{
    partial class FormTurnosPaciente
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private DataGridView dgvTurnos;
        private Button btnSolicitarTurno;
        private Button btnCancelarTurno;
        private Button btnActualizar;
        private Button btnCerrar;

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
            lblSubtitulo = new Label();
            dgvTurnos = new DataGridView();
            btnSolicitarTurno = new Button();
            btnCancelarTurno = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(300, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📋 Mis Turnos Médicos";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.DimGray;
            lblSubtitulo.Location = new Point(22, 50);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(390, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Consulta el estado de tus consultas y gestioná tus turnos.";
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualizar.Location = new Point(780, 25);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 36);
            btnActualizar.TabIndex = 2;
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
            dgvTurnos.Location = new Point(20, 80);
            dgvTurnos.MultiSelect = false;
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.ReadOnly = true;
            dgvTurnos.RowHeadersVisible = false;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTurnos.Size = new Size(870, 350);
            dgvTurnos.TabIndex = 3;
            dgvTurnos.CellFormatting += dgvTurnos_CellFormatting;
            // 
            // btnSolicitarTurno
            // 
            btnSolicitarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSolicitarTurno.BackColor = Color.FromArgb(13, 110, 253);
            btnSolicitarTurno.FlatStyle = FlatStyle.Flat;
            btnSolicitarTurno.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSolicitarTurno.ForeColor = Color.White;
            btnSolicitarTurno.Location = new Point(20, 445);
            btnSolicitarTurno.Name = "btnSolicitarTurno";
            btnSolicitarTurno.Size = new Size(200, 40);
            btnSolicitarTurno.TabIndex = 4;
            btnSolicitarTurno.Text = "📅 Solicitar Nuevo Turno";
            btnSolicitarTurno.UseVisualStyleBackColor = false;
            btnSolicitarTurno.Click += btnSolicitarTurno_Click;
            // 
            // btnCancelarTurno
            // 
            btnCancelarTurno.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelarTurno.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelarTurno.FlatStyle = FlatStyle.Flat;
            btnCancelarTurno.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelarTurno.ForeColor = Color.White;
            btnCancelarTurno.Location = new Point(235, 445);
            btnCancelarTurno.Name = "btnCancelarTurno";
            btnCancelarTurno.Size = new Size(160, 40);
            btnCancelarTurno.TabIndex = 5;
            btnCancelarTurno.Text = "❌ Cancelar Turno";
            btnCancelarTurno.UseVisualStyleBackColor = false;
            btnCancelarTurno.Click += btnCancelarTurno_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Location = new Point(780, 445);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 40);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FormTurnosPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(910, 505);
            Controls.Add(btnCerrar);
            Controls.Add(btnCancelarTurno);
            Controls.Add(btnSolicitarTurno);
            Controls.Add(dgvTurnos);
            Controls.Add(btnActualizar);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(700, 450);
            Name = "FormTurnosPaciente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mis Turnos Solicitados";
            Load += FormTurnosPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
