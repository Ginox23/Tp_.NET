namespace WinFormsApp
{
    partial class FormSolicitarTurno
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
            cmbEspecialidades = new ComboBox();
            cmbMedicos = new ComboBox();
            dtpFecha = new DateTimePicker();
            btnConfirmar = new Button();
            lblEstado = new Label();
            cmbHora = new ComboBox();
            SuspendLayout();
            // 
            // cmbEspecialidades
            // 
            cmbEspecialidades.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidades.FormattingEnabled = true;
            cmbEspecialidades.Location = new Point(58, 16);
            cmbEspecialidades.Name = "cmbEspecialidades";
            cmbEspecialidades.Size = new Size(467, 28);
            cmbEspecialidades.TabIndex = 0;
            cmbEspecialidades.SelectedIndexChanged += cmbEspecialidades_SelectedIndexChanged;
            // 
            // cmbMedicos
            // 
            cmbMedicos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicos.FormattingEnabled = true;
            cmbMedicos.Location = new Point(58, 59);
            cmbMedicos.Name = "cmbMedicos";
            cmbMedicos.Size = new Size(467, 28);
            cmbMedicos.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "";
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(58, 107);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(153, 27);
            dtpFecha.TabIndex = 2;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(59, 146);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(467, 34);
            btnConfirmar.TabIndex = 3;
            btnConfirmar.Text = "Confirmar Turno";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click_1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(62, 205);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 20);
            lblEstado.TabIndex = 4;
            // 
            // cmbHora
            // 
            cmbHora.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHora.FormattingEnabled = true;
            cmbHora.Location = new Point(217, 106);
            cmbHora.Name = "cmbHora";
            cmbHora.Size = new Size(179, 28);
            cmbHora.TabIndex = 5;
            // 
            // FormSolicitarTurno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbHora);
            Controls.Add(lblEstado);
            Controls.Add(btnConfirmar);
            Controls.Add(dtpFecha);
            Controls.Add(cmbMedicos);
            Controls.Add(cmbEspecialidades);
            Name = "FormSolicitarTurno";
            Text = "Form2";
            Load += FormSolicitarTurno_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbEspecialidades;
        private ComboBox cmbMedicos;
        private DateTimePicker dtpFecha;
        private Button btnConfirmar;
        private Label lblEstado;
        private ComboBox cmbHora;
    }
}