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
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBienvenida.Location = new Point(274, 21);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(70, 28);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "label1";
            // 
            // lblRolInfo
            // 
            lblRolInfo.AutoSize = true;
            lblRolInfo.Location = new Point(274, 63);
            lblRolInfo.Name = "lblRolInfo";
            lblRolInfo.Size = new Size(50, 20);
            lblRolInfo.TabIndex = 1;
            lblRolInfo.Text = "label1";
            // 
            // btnSacarTurno
            // 
            btnSacarTurno.Location = new Point(281, 96);
            btnSacarTurno.Name = "btnSacarTurno";
            btnSacarTurno.Size = new Size(144, 41);
            btnSacarTurno.TabIndex = 2;
            btnSacarTurno.Text = "Solicitar Turno";
            btnSacarTurno.UseVisualStyleBackColor = true;
            btnSacarTurno.Click += btnSacarTurno_Click;
            // 
            // btnVerTurnosMedico
            // 
            btnVerTurnosMedico.Location = new Point(281, 143);
            btnVerTurnosMedico.Name = "btnVerTurnosMedico";
            btnVerTurnosMedico.Size = new Size(145, 49);
            btnVerTurnosMedico.TabIndex = 3;
            btnVerTurnosMedico.Text = "Ver Mis Turnos Asignados";
            btnVerTurnosMedico.UseVisualStyleBackColor = true;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(281, 198);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(144, 53);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click_1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnVerTurnosMedico);
            Controls.Add(btnSacarTurno);
            Controls.Add(lblRolInfo);
            Controls.Add(lblBienvenida);
            Name = "FormMain";
            Text = "Form2";
            Load += FormMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Label lblRolInfo;
        private Button btnSacarTurno;
        private Button btnVerTurnosMedico;
        private Button btnCerrarSesion;
    }
}