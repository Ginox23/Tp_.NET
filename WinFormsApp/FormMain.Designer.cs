namespace WinFormsApp
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBienvenida = new Label();
            lblRolInfo = new Label();
            flpMenu = new FlowLayoutPanel();
            btnSacarTurno = new Button();
            btnMisTurnosPaciente = new Button();
            btnVerTurnosMedico = new Button();
            btnCargarEspecialidad = new Button();
            btnCargarMedico = new Button();
            btnGestionPacientes = new Button();
            btnGestionAdmin = new Button();
            btnReporteTurnos = new Button();
            btnReporteLiquidacion = new Button();
            btnCerrarSesion = new Button();
            flpMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBienvenida.Location = new Point(30, 20);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(130, 30);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Bienvenido";
            // 
            // lblRolInfo
            // 
            lblRolInfo.AutoSize = true;
            lblRolInfo.Location = new Point(32, 55);
            lblRolInfo.Name = "lblRolInfo";
            lblRolInfo.Size = new Size(50, 20);
            lblRolInfo.TabIndex = 1;
            lblRolInfo.Text = "Rol:";
            // 
            // flpMenu
            // 
            flpMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpMenu.AutoScroll = true;
            flpMenu.Controls.Add(btnSacarTurno);
            flpMenu.Controls.Add(btnMisTurnosPaciente);
            flpMenu.Controls.Add(btnVerTurnosMedico);
            flpMenu.Controls.Add(btnCargarEspecialidad);
            flpMenu.Controls.Add(btnCargarMedico);
            flpMenu.Controls.Add(btnGestionPacientes);
            flpMenu.Controls.Add(btnGestionAdmin);
            flpMenu.Controls.Add(btnReporteTurnos);
            flpMenu.Controls.Add(btnReporteLiquidacion);
            flpMenu.Controls.Add(btnCerrarSesion);
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(30, 90);
            flpMenu.Name = "flpMenu";
            flpMenu.Size = new Size(520, 410);
            flpMenu.TabIndex = 2;
            flpMenu.WrapContents = false;
            // 
            // btnSacarTurno
            // 
            btnSacarTurno.BackColor = Color.FromArgb(13, 110, 253);
            btnSacarTurno.FlatStyle = FlatStyle.Flat;
            btnSacarTurno.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSacarTurno.ForeColor = Color.White;
            btnSacarTurno.Location = new Point(3, 3);
            btnSacarTurno.Margin = new Padding(3, 3, 3, 6);
            btnSacarTurno.Name = "btnSacarTurno";
            btnSacarTurno.Size = new Size(480, 42);
            btnSacarTurno.TabIndex = 0;
            btnSacarTurno.Text = "📅 Solicitar Nuevo Turno";
            btnSacarTurno.UseVisualStyleBackColor = false;
            btnSacarTurno.Click += btnSacarTurno_Click;
            // 
            // btnMisTurnosPaciente
            // 
            btnMisTurnosPaciente.BackColor = Color.FromArgb(102, 16, 242);
            btnMisTurnosPaciente.FlatStyle = FlatStyle.Flat;
            btnMisTurnosPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMisTurnosPaciente.ForeColor = Color.White;
            btnMisTurnosPaciente.Location = new Point(3, 54);
            btnMisTurnosPaciente.Margin = new Padding(3, 3, 3, 6);
            btnMisTurnosPaciente.Name = "btnMisTurnosPaciente";
            btnMisTurnosPaciente.Size = new Size(480, 42);
            btnMisTurnosPaciente.TabIndex = 1;
            btnMisTurnosPaciente.Text = "📋 Mis Turnos Solicitados";
            btnMisTurnosPaciente.UseVisualStyleBackColor = false;
            btnMisTurnosPaciente.Click += btnMisTurnosPaciente_Click;
            // 
            // btnVerTurnosMedico
            // 
            btnVerTurnosMedico.BackColor = Color.FromArgb(32, 201, 151);
            btnVerTurnosMedico.FlatStyle = FlatStyle.Flat;
            btnVerTurnosMedico.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerTurnosMedico.ForeColor = Color.White;
            btnVerTurnosMedico.Location = new Point(3, 54);
            btnVerTurnosMedico.Margin = new Padding(3, 3, 3, 6);
            btnVerTurnosMedico.Name = "btnVerTurnosMedico";
            btnVerTurnosMedico.Size = new Size(480, 42);
            btnVerTurnosMedico.TabIndex = 1;
            btnVerTurnosMedico.Text = "🩺 Turnos y Prestaciones (Maestro-Detalle)";
            btnVerTurnosMedico.UseVisualStyleBackColor = false;
            btnVerTurnosMedico.Click += btnVerTurnosMedico_Click;
            // 
            // btnCargarEspecialidad
            // 
            btnCargarEspecialidad.Location = new Point(3, 105);
            btnCargarEspecialidad.Margin = new Padding(3, 3, 3, 6);
            btnCargarEspecialidad.Name = "btnCargarEspecialidad";
            btnCargarEspecialidad.Size = new Size(480, 40);
            btnCargarEspecialidad.TabIndex = 2;
            btnCargarEspecialidad.Text = "🩺 Gestión de Especialidades (CRUD)";
            btnCargarEspecialidad.UseVisualStyleBackColor = true;
            btnCargarEspecialidad.Click += btnCargarEspecialidad_Click;
            // 
            // btnCargarMedico
            // 
            btnCargarMedico.Location = new Point(3, 154);
            btnCargarMedico.Margin = new Padding(3, 3, 3, 6);
            btnCargarMedico.Name = "btnCargarMedico";
            btnCargarMedico.Size = new Size(480, 40);
            btnCargarMedico.TabIndex = 3;
            btnCargarMedico.Text = "👨‍⚕️ Gestión de Médicos (CRUD)";
            btnCargarMedico.UseVisualStyleBackColor = true;
            btnCargarMedico.Click += btnCargarMedico_Click;
            // 
            // btnGestionPacientes
            // 
            btnGestionPacientes.Location = new Point(3, 203);
            btnGestionPacientes.Margin = new Padding(3, 3, 3, 6);
            btnGestionPacientes.Name = "btnGestionPacientes";
            btnGestionPacientes.Size = new Size(480, 40);
            btnGestionPacientes.TabIndex = 4;
            btnGestionPacientes.Text = "👥 Gestión de Pacientes (CRUD)";
            btnGestionPacientes.UseVisualStyleBackColor = true;
            btnGestionPacientes.Click += btnGestionPacientes_Click;
            // 
            // btnGestionAdmin
            // 
            btnGestionAdmin.Location = new Point(3, 252);
            btnGestionAdmin.Margin = new Padding(3, 3, 3, 6);
            btnGestionAdmin.Name = "btnGestionAdmin";
            btnGestionAdmin.Size = new Size(480, 40);
            btnGestionAdmin.TabIndex = 5;
            btnGestionAdmin.Text = "⚙️ Gestión de Usuarios y Solicitudes";
            btnGestionAdmin.UseVisualStyleBackColor = true;
            btnGestionAdmin.Click += btnGestionAdmin_Click;
            // 
            // btnReporteTurnos
            // 
            btnReporteTurnos.BackColor = Color.FromArgb(108, 117, 125);
            btnReporteTurnos.FlatStyle = FlatStyle.Flat;
            btnReporteTurnos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReporteTurnos.ForeColor = Color.White;
            btnReporteTurnos.Location = new Point(3, 301);
            btnReporteTurnos.Margin = new Padding(3, 3, 3, 6);
            btnReporteTurnos.Name = "btnReporteTurnos";
            btnReporteTurnos.Size = new Size(480, 40);
            btnReporteTurnos.TabIndex = 6;
            btnReporteTurnos.Text = "📊 Reporte 1: Estadísticas con Gráficos";
            btnReporteTurnos.UseVisualStyleBackColor = false;
            btnReporteTurnos.Click += btnReporteTurnos_Click;
            // 
            // btnReporteLiquidacion
            // 
            btnReporteLiquidacion.BackColor = Color.FromArgb(108, 117, 125);
            btnReporteLiquidacion.FlatStyle = FlatStyle.Flat;
            btnReporteLiquidacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReporteLiquidacion.ForeColor = Color.White;
            btnReporteLiquidacion.Location = new Point(3, 350);
            btnReporteLiquidacion.Margin = new Padding(3, 3, 3, 6);
            btnReporteLiquidacion.Name = "btnReporteLiquidacion";
            btnReporteLiquidacion.Size = new Size(480, 40);
            btnReporteLiquidacion.TabIndex = 7;
            btnReporteLiquidacion.Text = "📑 Reporte 2: Liquidación de Prestaciones";
            btnReporteLiquidacion.UseVisualStyleBackColor = false;
            btnReporteLiquidacion.Click += btnReporteLiquidacion_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(220, 53, 69);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(3, 399);
            btnCerrarSesion.Margin = new Padding(3, 10, 3, 6);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(480, 40);
            btnCerrarSesion.TabIndex = 8;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click_1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 530);
            Controls.Add(flpMenu);
            Controls.Add(lblRolInfo);
            Controls.Add(lblBienvenida);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel Principal - Turnos Médicos";
            Load += FormMain_Load;
            flpMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblRolInfo;
        private FlowLayoutPanel flpMenu;
        private Button btnSacarTurno;
        private Button btnMisTurnosPaciente;
        private Button btnVerTurnosMedico;
        private Button btnCargarEspecialidad;
        private Button btnCargarMedico;
        private Button btnGestionPacientes;
        private Button btnGestionAdmin;
        private Button btnReporteTurnos;
        private Button btnReporteLiquidacion;
        private Button btnCerrarSesion;
    }
}
