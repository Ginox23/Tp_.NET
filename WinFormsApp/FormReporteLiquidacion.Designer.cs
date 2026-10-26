namespace WinFormsApp
{
    partial class FormReporteLiquidacion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fontHeader?.Dispose();
                _fontSub?.Dispose();
                _fontTh?.Dispose();
                _fontTd?.Dispose();
                _fontTotal?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            grpFiltros = new GroupBox();
            cmbMedicos = new ComboBox();
            lblMedico = new Label();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnFiltrar = new Button();
            btnImprimir = new Button();
            pnlKpis = new Panel();
            lblTotalAtenciones = new Label();
            lblTotalPrestaciones = new Label();
            lblTotalFacturado = new Label();
            dgvLiquidacion = new DataGridView();
            grpFiltros.SuspendLayout();
            pnlKpis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiquidacion).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(570, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📑 Reporte 2: Historial y Liquidación de Prestaciones";
            // 
            // grpFiltros
            // 
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Controls.Add(cmbMedicos);
            grpFiltros.Controls.Add(lblMedico);
            grpFiltros.Controls.Add(lblDesde);
            grpFiltros.Controls.Add(dtpDesde);
            grpFiltros.Controls.Add(lblHasta);
            grpFiltros.Controls.Add(dtpHasta);
            grpFiltros.Controls.Add(btnFiltrar);
            grpFiltros.Controls.Add(btnImprimir);
            grpFiltros.Location = new Point(20, 50);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.Size = new Size(980, 70);
            grpFiltros.TabIndex = 1;
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Criterios de Liquidación";
            // 
            // cmbMedicos
            // 
            cmbMedicos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicos.FormattingEnabled = true;
            cmbMedicos.Location = new Point(90, 26);
            cmbMedicos.Name = "cmbMedicos";
            cmbMedicos.Size = new Size(230, 28);
            cmbMedicos.TabIndex = 1;
            // 
            // lblMedico
            // 
            lblMedico.AutoSize = true;
            lblMedico.Location = new Point(20, 29);
            lblMedico.Name = "lblMedico";
            lblMedico.Size = new Size(61, 20);
            lblMedico.TabIndex = 0;
            lblMedico.Text = "Médico:";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(340, 29);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 20);
            lblDesde.TabIndex = 2;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(398, 26);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(115, 27);
            dtpDesde.TabIndex = 3;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(530, 29);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(50, 20);
            lblHasta.TabIndex = 4;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(585, 26);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(115, 27);
            dtpHasta.TabIndex = 5;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.DodgerBlue;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(720, 24);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(110, 32);
            btnFiltrar.TabIndex = 6;
            btnFiltrar.Text = "🔍 Liquidar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(840, 24);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(125, 32);
            btnImprimir.TabIndex = 7;
            btnImprimir.Text = "🖨️ Imprimir...";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // pnlKpis
            // 
            pnlKpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlKpis.Controls.Add(lblTotalAtenciones);
            pnlKpis.Controls.Add(lblTotalPrestaciones);
            pnlKpis.Controls.Add(lblTotalFacturado);
            pnlKpis.Location = new Point(20, 130);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.Size = new Size(980, 50);
            pnlKpis.TabIndex = 2;
            // 
            // lblTotalAtenciones
            // 
            lblTotalAtenciones.BackColor = Color.FromArgb(235, 243, 255);
            lblTotalAtenciones.BorderStyle = BorderStyle.FixedSingle;
            lblTotalAtenciones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalAtenciones.ForeColor = Color.FromArgb(13, 110, 253);
            lblTotalAtenciones.Location = new Point(0, 0);
            lblTotalAtenciones.Name = "lblTotalAtenciones";
            lblTotalAtenciones.Size = new Size(310, 48);
            lblTotalAtenciones.TabIndex = 0;
            lblTotalAtenciones.Text = "ATENCIONES: 0";
            lblTotalAtenciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalPrestaciones
            // 
            lblTotalPrestaciones.BackColor = Color.FromArgb(235, 250, 238);
            lblTotalPrestaciones.BorderStyle = BorderStyle.FixedSingle;
            lblTotalPrestaciones.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalPrestaciones.ForeColor = Color.FromArgb(25, 135, 84);
            lblTotalPrestaciones.Location = new Point(330, 0);
            lblTotalPrestaciones.Name = "lblTotalPrestaciones";
            lblTotalPrestaciones.Size = new Size(310, 48);
            lblTotalPrestaciones.TabIndex = 1;
            lblTotalPrestaciones.Text = "PRESTACIONES: 0";
            lblTotalPrestaciones.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalFacturado
            // 
            lblTotalFacturado.BackColor = Color.FromArgb(255, 250, 235);
            lblTotalFacturado.BorderStyle = BorderStyle.FixedSingle;
            lblTotalFacturado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalFacturado.ForeColor = Color.FromArgb(217, 119, 6);
            lblTotalFacturado.Location = new Point(660, 0);
            lblTotalFacturado.Name = "lblTotalFacturado";
            lblTotalFacturado.Size = new Size(320, 48);
            lblTotalFacturado.TabIndex = 2;
            lblTotalFacturado.Text = "TOTAL FACTURADO: $0.00";
            lblTotalFacturado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvLiquidacion
            // 
            dgvLiquidacion.AllowUserToAddRows = false;
            dgvLiquidacion.AllowUserToDeleteRows = false;
            dgvLiquidacion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLiquidacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiquidacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLiquidacion.Location = new Point(20, 190);
            dgvLiquidacion.MultiSelect = false;
            dgvLiquidacion.Name = "dgvLiquidacion";
            dgvLiquidacion.ReadOnly = true;
            dgvLiquidacion.RowHeadersVisible = false;
            dgvLiquidacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLiquidacion.Size = new Size(980, 370);
            dgvLiquidacion.TabIndex = 3;
            // 
            // FormReporteLiquidacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 580);
            Controls.Add(dgvLiquidacion);
            Controls.Add(pnlKpis);
            Controls.Add(grpFiltros);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(950, 500);
            Name = "FormReporteLiquidacion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reporte de Liquidación de Prestaciones";
            Load += FormReporteLiquidacion_Load;
            grpFiltros.ResumeLayout(false);
            grpFiltros.PerformLayout();
            pnlKpis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLiquidacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private GroupBox grpFiltros;
        private ComboBox cmbMedicos;
        private Label lblMedico;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnFiltrar;
        private Button btnImprimir;
        private Panel pnlKpis;
        private Label lblTotalAtenciones;
        private Label lblTotalPrestaciones;
        private Label lblTotalFacturado;
        private DataGridView dgvLiquidacion;
    }
}
