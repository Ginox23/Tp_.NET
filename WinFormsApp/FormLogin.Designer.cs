namespace WinFormsApp
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtUsuario = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lnkRegistrarse = new LinkLabel();
            lblMensaje = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(148, 87);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(213, 84);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(213, 27);
            txtUsuario.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(124, 129);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 2;
            label2.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(213, 126);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(213, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(213, 171);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(213, 61);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar Sesión";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lnkRegistrarse
            // 
            lnkRegistrarse.AutoSize = true;
            lnkRegistrarse.Location = new Point(213, 242);
            lnkRegistrarse.Name = "lnkRegistrarse";
            lnkRegistrarse.Size = new Size(228, 20);
            lnkRegistrarse.TabIndex = 6;
            lnkRegistrarse.TabStop = true;
            lnkRegistrarse.Text = "¿No tenés cuenta? Registrate acá";
            lnkRegistrarse.LinkClicked += lnkRegistrarse_LinkClicked;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.ForeColor = SystemColors.ActiveCaptionText;
            lblMensaje.Location = new Point(188, 275);
            lblMensaje.MaximumSize = new Size(350, 40);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(265, 20);
            lblMensaje.TabIndex = 5;
            lblMensaje.Text = "Por favor, ingrese usuario y contraseña.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 712);
            Controls.Add(lnkRegistrarse);
            Controls.Add(lblMensaje);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsuario);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Inicio de Sesión";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUsuario;
        private Label label2;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel lnkRegistrarse;
        private Label lblMensaje;
    }
}
