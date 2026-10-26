namespace WinFormsApp
{
    partial class FormReporteTurnos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fontTitulo?.Dispose();
                _fontEtiqueta?.Dispose();
                _fontAviso?.Dispose();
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
            btnFiltrar = new Button();
            btnTodos = new Button();
            dtpHasta = new DateTimePicker();
            lblHasta = new Label();
            dtpDesde = new DateTimePicker();
            lblDesde = new Label();
            pnlKpis = new Panel();
            lblTotal = new Label();
            lblConfirmados = new Label();
            lblPendientes = new Label();
            lblCancelados = new Label();
            pnlGrafico = new Panel();
            dgvDesglose = new DataGridView();
            lblTablaTitulo = new Label();
            grpFiltros.SuspendLayout();
            pnlKpis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDesglose).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(540, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "📊 Reporte 1: Estadísticas y Gráficos de Turnos";
            // 
            // grpFiltros
            // 
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Controls.Add(btnFiltrar);
            grpFiltros.Controls.Add(btnTodos);
            grpFiltros.Controls.Add(dtpHasta);
            grpFiltros.Controls.Add(lblHasta);
            grpFiltros.Controls.Add(dtpDesde);
            grpFiltros.Controls.Add(lblDesde);
            grpFiltros.Location = new Point(20, 50);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.Size = new Size(960, 65);
            grpFiltros.TabIndex = 1;
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Filtros por Período";
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.DodgerBlue;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(540, 22);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(110, 31);
            btnFiltrar.TabIndex = 4;
            btnFiltrar.Text = "🔍 Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(660, 22);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(110, 31);
            btnTodos.TabIndex = 5;
            btnTodos.Text = "🔄 Ver Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(380, 24);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(130, 27);
            dtpHasta.TabIndex = 3;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(290, 27);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(90, 20);
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Fecha Hasta:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(130, 24);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(130, 27);
            dtpDesde.TabIndex = 1;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(30, 27);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(94, 20);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Fecha Desde:";
            // 
            // pnlKpis
            // 
            pnlKpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlKpis.Controls.Add(lblTotal);
            pnlKpis.Controls.Add(lblConfirmados);
            pnlKpis.Controls.Add(lblPendientes);
            pnlKpis.Controls.Add(lblCancelados);
            pnlKpis.Location = new Point(20, 120);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.Size = new Size(960, 50);
            pnlKpis.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.FromArgb(235, 243, 255);
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(13, 110, 253);
            lblTotal.Location = new Point(0, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(230, 48);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "TOTAL TURNOS: 0";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblConfirmados
            // 
            lblConfirmados.BackColor = Color.FromArgb(235, 250, 238);
            lblConfirmados.BorderStyle = BorderStyle.FixedSingle;
            lblConfirmados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConfirmados.ForeColor = Color.FromArgb(25, 135, 84);
            lblConfirmados.Location = new Point(240, 0);
            lblConfirmados.Name = "lblConfirmados";
            lblConfirmados.Size = new Size(230, 48);
            lblConfirmados.TabIndex = 1;
            lblConfirmados.Text = "CONFIRMADOS: 0";
            lblConfirmados.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPendientes
            // 
            lblPendientes.BackColor = Color.FromArgb(255, 250, 235);
            lblPendientes.BorderStyle = BorderStyle.FixedSingle;
            lblPendientes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPendientes.ForeColor = Color.FromArgb(217, 119, 6);
            lblPendientes.Location = new Point(480, 0);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(230, 48);
            lblPendientes.TabIndex = 2;
            lblPendientes.Text = "PENDIENTES: 0";
            lblPendientes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCancelados
            // 
            lblCancelados.BackColor = Color.FromArgb(255, 238, 240);
            lblCancelados.BorderStyle = BorderStyle.FixedSingle;
            lblCancelados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCancelados.ForeColor = Color.FromArgb(220, 53, 69);
            lblCancelados.Location = new Point(720, 0);
            lblCancelados.Name = "lblCancelados";
            lblCancelados.Size = new Size(240, 48);
            lblCancelados.TabIndex = 3;
            lblCancelados.Text = "CANCELADOS: 0";
            lblCancelados.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlGrafico
            // 
            pnlGrafico.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrafico.BackColor = Color.White;
            pnlGrafico.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafico.Location = new Point(20, 180);
            pnlGrafico.Name = "pnlGrafico";
            pnlGrafico.Size = new Size(960, 260);
            pnlGrafico.TabIndex = 3;
            pnlGrafico.Paint += pnlGrafico_Paint;
            // 
            // dgvDesglose
            // 
            dgvDesglose.AllowUserToAddRows = false;
            dgvDesglose.AllowUserToDeleteRows = false;
            dgvDesglose.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDesglose.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDesglose.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDesglose.Location = new Point(20, 475);
            dgvDesglose.MultiSelect = false;
            dgvDesglose.Name = "dgvDesglose";
            dgvDesglose.ReadOnly = true;
            dgvDesglose.RowHeadersVisible = false;
            dgvDesglose.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDesglose.Size = new Size(960, 160);
            dgvDesglose.TabIndex = 4;
            // 
            // lblTablaTitulo
            // 
            lblTablaTitulo.AutoSize = true;
            lblTablaTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTablaTitulo.Location = new Point(20, 450);
            lblTablaTitulo.Name = "lblTablaTitulo";
            lblTablaTitulo.Size = new Size(322, 23);
            lblTablaTitulo.TabIndex = 5;
            lblTablaTitulo.Text = "📋 Detalle Analítico por Especialidad:";
            // 
            // FormReporteTurnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(lblTablaTitulo);
            Controls.Add(dgvDesglose);
            Controls.Add(pnlGrafico);
            Controls.Add(pnlKpis);
            Controls.Add(grpFiltros);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(980, 600);
            Name = "FormReporteTurnos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reporte de Estadísticas con Gráficos";
            Load += FormReporteTurnos_Load;
            grpFiltros.ResumeLayout(false);
            grpFiltros.PerformLayout();
            pnlKpis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDesglose).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private GroupBox grpFiltros;
        private Button btnFiltrar;
        private Button btnTodos;
        private DateTimePicker dtpHasta;
        private Label lblHasta;
        private DateTimePicker dtpDesde;
        private Label lblDesde;
        private Panel pnlKpis;
        private Label lblTotal;
        private Label lblConfirmados;
        private Label lblPendientes;
        private Label lblCancelados;
        private Panel pnlGrafico;
        private DataGridView dgvDesglose;
        private Label lblTablaTitulo;
    }
}
