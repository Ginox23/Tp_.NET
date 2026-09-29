namespace WinFormsApp
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBienvenida = new Label();
            lblRolInfo = new Label();
            btnSacarTurno = new Button();
            btnVerTurnosMedico = new Button();
            btnCargarMedico = new Button();
            btnCargarEspecialidad = new Button();
            btnGestionAdmin = new Button();
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBienvenida.Location = new Point(230, 25);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(120, 28);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Bienvenido";
            // 
            // lblRolInfo
            // 
            lblRolInfo.AutoSize = true;
            lblRolInfo.Location = new Point(230, 65);
            lblRolInfo.Name = "lblRolInfo";
            lblRolInfo.Size = new Size(50, 20);
            lblRolInfo.TabIndex = 1;
            lblRolInfo.Text = "Rol:";
            // 
            // btnSacarTurno
            // 
            btnSacarTurno.Location = new Point(230, 105);
            btnSacarTurno.Name = "btnSacarTurno";
            btnSacarTurno.Size = new Size(260, 42);
            btnSacarTurno.TabIndex = 2;
            btnSacarTurno.Text = "Solicitar Turno";
            btnSacarTurno.UseVisualStyleBackColor = true;
            btnSacarTurno.Click += btnSacarTurno_Click;
            // 
            // btnVerTurnosMedico
            // 
            btnVerTurnosMedico.Location = new Point(230, 105);
            btnVerTurnosMedico.Name = "btnVerTurnosMedico";
            btnVerTurnosMedico.Size = new Size(260, 42);
            btnVerTurnosMedico.TabIndex = 3;
            btnVerTurnosMedico.Text = "Ver Mis Turnos Asignados";
            btnVerTurnosMedico.UseVisualStyleBackColor = true;
            btnVerTurnosMedico.Click += btnVerTurnosMedico_Click;
            // 
            // btnCargarMedico
            // 
            btnCargarMedico.Location = new Point(230, 105);
            btnCargarMedico.Name = "btnCargarMedico";
            btnCargarMedico.Size = new Size(260, 42);
            btnCargarMedico.TabIndex = 4;
            btnCargarMedico.Text = "➕ Cargar Nuevo Médico";
            btnCargarMedico.UseVisualStyleBackColor = true;
            btnCargarMedico.Click += btnCargarMedico_Click;
            // 
            // btnCargarEspecialidad
            // 
            btnCargarEspecialidad.Location = new Point(230, 155);
            btnCargarEspecialidad.Name = "btnCargarEspecialidad";
            btnCargarEspecialidad.Size = new Size(260, 42);
            btnCargarEspecialidad.TabIndex = 5;
            btnCargarEspecialidad.Text = "➕ Cargar Nueva Especialidad";
            btnCargarEspecialidad.UseVisualStyleBackColor = true;
            btnCargarEspecialidad.Click += btnCargarEspecialidad_Click;
            // 
            // btnGestionAdmin
            // 
            btnGestionAdmin.BackColor = Color.SlateGray;
            btnGestionAdmin.FlatStyle = FlatStyle.Flat;
            btnGestionAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGestionAdmin.ForeColor = Color.White;
            btnGestionAdmin.Location = new Point(230, 205);
            btnGestionAdmin.Name = "btnGestionAdmin";
            btnGestionAdmin.Size = new Size(260, 42);
            btnGestionAdmin.TabIndex = 6;
            btnGestionAdmin.Text = "⚙️ Gestión de Usuarios y Listados";
            btnGestionAdmin.UseVisualStyleBackColor = false;
            btnGestionAdmin.Click += btnGestionAdmin_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(230, 260);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(260, 42);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click_1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 340);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnGestionAdmin);
            Controls.Add(btnCargarEspecialidad);
            Controls.Add(btnCargarMedico);
            Controls.Add(btnVerTurnosMedico);
            Controls.Add(btnSacarTurno);
            Controls.Add(lblRolInfo);
            Controls.Add(lblBienvenida);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel Principal - Turnos Médicos";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblRolInfo;
        private Button btnSacarTurno;
        private Button btnVerTurnosMedico;
        private Button btnCargarMedico;
        private Button btnCargarEspecialidad;
        private Button btnGestionAdmin;
        private Button btnCerrarSesion;
    }
}