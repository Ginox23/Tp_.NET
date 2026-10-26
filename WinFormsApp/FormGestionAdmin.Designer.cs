namespace WinFormsApp
{
    partial class FormGestionAdmin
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
            lblTitulo = new Label();
            grpBusqueda = new GroupBox();
            lblMensajeAccion = new Label();
            btnActivar = new Button();
            btnBajaLogica = new Button();
            lblInfoUsuario = new Label();
            btnBuscar = new Button();
            txtNombreUsuario = new TextBox();
            lblNombreUsuario = new Label();
            grpListados = new GroupBox();
            btnVerPacientes = new Button();
            btnVerMedicosUsuarios = new Button();
            btnVerEspecialidades = new Button();
            btnVerDetallesAtencion = new Button();
            btnVerSolicitudesPendientes = new Button();
            btnAprobarSolicitud = new Button();
            btnRechazarSolicitud = new Button();
            lblTituloGrilla = new Label();
            btnVerUsuarios = new Button();
            dgvResultados = new DataGridView();
            btnCerrar = new Button();
            btnCerrarSesionAdmin = new Button();
            grpBusqueda.SuspendLayout();
            grpListados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(410, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de Usuarios y Consultas";
            // 
            // grpBusqueda
            // 
            grpBusqueda.Controls.Add(lblMensajeAccion);
            grpBusqueda.Controls.Add(btnActivar);
            grpBusqueda.Controls.Add(btnBajaLogica);
            grpBusqueda.Controls.Add(lblInfoUsuario);
            grpBusqueda.Controls.Add(btnBuscar);
            grpBusqueda.Controls.Add(txtNombreUsuario);
            grpBusqueda.Controls.Add(lblNombreUsuario);
            grpBusqueda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpBusqueda.Location = new Point(20, 55);
            grpBusqueda.Name = "grpBusqueda";
            grpBusqueda.Size = new Size(840, 140);
            grpBusqueda.TabIndex = 1;
            grpBusqueda.TabStop = false;
            grpBusqueda.Text = "Búsqueda y Baja Lógica de Usuario";
            // 
            // lblMensajeAccion
            // 
            lblMensajeAccion.AutoSize = true;
            lblMensajeAccion.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblMensajeAccion.Location = new Point(15, 108);
            lblMensajeAccion.Name = "lblMensajeAccion";
            lblMensajeAccion.Size = new Size(0, 20);
            lblMensajeAccion.TabIndex = 6;
            // 
            // btnActivar
            // 
            btnActivar.BackColor = Color.ForestGreen;
            btnActivar.FlatStyle = FlatStyle.Flat;
            btnActivar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActivar.ForeColor = Color.White;
            btnActivar.Location = new Point(490, 100);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(120, 35);
            btnActivar.TabIndex = 5;
            btnActivar.Text = "Reactivar";
            btnActivar.UseVisualStyleBackColor = false;
            btnActivar.Visible = false;
            btnActivar.Click += btnActivar_Click;
            // 
            // btnBajaLogica
            // 
            btnBajaLogica.BackColor = Color.Crimson;
            btnBajaLogica.FlatStyle = FlatStyle.Flat;
            btnBajaLogica.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBajaLogica.ForeColor = Color.White;
            btnBajaLogica.Location = new Point(490, 100);
            btnBajaLogica.Name = "btnBajaLogica";
            btnBajaLogica.Size = new Size(120, 35);
            btnBajaLogica.TabIndex = 4;
            btnBajaLogica.Text = "Desactivar";
            btnBajaLogica.UseVisualStyleBackColor = false;
            btnBajaLogica.Visible = false;
            btnBajaLogica.Click += btnBajaLogica_Click;
            // 
            // lblInfoUsuario
            // 
            lblInfoUsuario.AutoSize = true;
            lblInfoUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblInfoUsuario.Location = new Point(15, 75);
            lblInfoUsuario.Name = "lblInfoUsuario";
            lblInfoUsuario.Size = new Size(276, 20);
            lblInfoUsuario.TabIndex = 3;
            lblInfoUsuario.Text = "Ingrese un usuario para ver su estado.";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(490, 26);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(130, 32);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(180, 28);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(290, 27);
            txtNombreUsuario.TabIndex = 1;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblNombreUsuario.Location = new Point(15, 31);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(142, 20);
            lblNombreUsuario.TabIndex = 0;
            lblNombreUsuario.Text = "Nombre de Usuario:";
            // 
            // grpListados
            // 
            grpListados.Controls.Add(btnVerPacientes);
            grpListados.Controls.Add(btnVerMedicosUsuarios);
            grpListados.Controls.Add(btnVerUsuarios);
            grpListados.Controls.Add(btnVerEspecialidades);
            grpListados.Controls.Add(btnVerDetallesAtencion);
            grpListados.Controls.Add(btnVerSolicitudesPendientes);
            grpListados.Controls.Add(btnAprobarSolicitud);
            grpListados.Controls.Add(btnRechazarSolicitud);
            grpListados.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpListados.Location = new Point(20, 205);
            grpListados.Name = "grpListados";
            grpListados.Size = new Size(840, 125);
            grpListados.TabIndex = 2;
            grpListados.TabStop = false;
            grpListados.Text = "Consultas Rápidas (GET) y Solicitudes";
            // 
            // btnVerPacientes
            // 
            btnVerPacientes.BackColor = Color.MediumSeaGreen;
            btnVerPacientes.FlatStyle = FlatStyle.Flat;
            btnVerPacientes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerPacientes.ForeColor = Color.White;
            btnVerPacientes.Location = new Point(15, 26);
            btnVerPacientes.Name = "btnVerPacientes";
            btnVerPacientes.Size = new Size(195, 38);
            btnVerPacientes.TabIndex = 0;
            btnVerPacientes.Text = "👥 Ver Pacientes";
            btnVerPacientes.UseVisualStyleBackColor = false;
            btnVerPacientes.Click += btnVerPacientes_Click;
            // 
            // btnVerMedicosUsuarios
            // 
            btnVerMedicosUsuarios.BackColor = Color.SteelBlue;
            btnVerMedicosUsuarios.FlatStyle = FlatStyle.Flat;
            btnVerMedicosUsuarios.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerMedicosUsuarios.ForeColor = Color.White;
            btnVerMedicosUsuarios.Location = new Point(220, 26);
            btnVerMedicosUsuarios.Name = "btnVerMedicosUsuarios";
            btnVerMedicosUsuarios.Size = new Size(195, 38);
            btnVerMedicosUsuarios.TabIndex = 1;
            btnVerMedicosUsuarios.Text = "👨‍⚕️ Ver Médicos";
            btnVerMedicosUsuarios.UseVisualStyleBackColor = false;
            btnVerMedicosUsuarios.Click += btnVerMedicosUsuarios_Click;
            // 
            // btnVerUsuarios
            // 
            btnVerUsuarios.BackColor = Color.SlateGray;
            btnVerUsuarios.FlatStyle = FlatStyle.Flat;
            btnVerUsuarios.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerUsuarios.ForeColor = Color.White;
            btnVerUsuarios.Location = new Point(425, 26);
            btnVerUsuarios.Name = "btnVerUsuarios";
            btnVerUsuarios.Size = new Size(195, 38);
            btnVerUsuarios.TabIndex = 2;
            btnVerUsuarios.Text = "📋 Todos los Usuarios";
            btnVerUsuarios.UseVisualStyleBackColor = false;
            btnVerUsuarios.Click += btnVerUsuarios_Click;
            // 
            // btnVerEspecialidades
            // 
            btnVerEspecialidades.BackColor = Color.Teal;
            btnVerEspecialidades.FlatStyle = FlatStyle.Flat;
            btnVerEspecialidades.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerEspecialidades.ForeColor = Color.White;
            btnVerEspecialidades.Location = new Point(630, 26);
            btnVerEspecialidades.Name = "btnVerEspecialidades";
            btnVerEspecialidades.Size = new Size(195, 38);
            btnVerEspecialidades.TabIndex = 3;
            btnVerEspecialidades.Text = "🩺 Especialidades";
            btnVerEspecialidades.UseVisualStyleBackColor = false;
            btnVerEspecialidades.Click += btnVerEspecialidades_Click;
            // 
            // btnVerDetallesAtencion
            // 
            btnVerDetallesAtencion.BackColor = Color.DarkOrange;
            btnVerDetallesAtencion.FlatStyle = FlatStyle.Flat;
            btnVerDetallesAtencion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerDetallesAtencion.ForeColor = Color.White;
            btnVerDetallesAtencion.Location = new Point(15, 72);
            btnVerDetallesAtencion.Name = "btnVerDetallesAtencion";
            btnVerDetallesAtencion.Size = new Size(195, 38);
            btnVerDetallesAtencion.TabIndex = 4;
            btnVerDetallesAtencion.Text = "🧾 Detalle de Atención";
            btnVerDetallesAtencion.UseVisualStyleBackColor = false;
            btnVerDetallesAtencion.Click += btnVerDetallesAtencion_Click;
            // 
            // btnVerSolicitudesPendientes
            // 
            btnVerSolicitudesPendientes.BackColor = Color.Indigo;
            btnVerSolicitudesPendientes.FlatStyle = FlatStyle.Flat;
            btnVerSolicitudesPendientes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVerSolicitudesPendientes.ForeColor = Color.White;
            btnVerSolicitudesPendientes.Location = new Point(220, 72);
            btnVerSolicitudesPendientes.Name = "btnVerSolicitudesPendientes";
            btnVerSolicitudesPendientes.Size = new Size(195, 38);
            btnVerSolicitudesPendientes.TabIndex = 5;
            btnVerSolicitudesPendientes.Text = "📥 Solicitudes";
            btnVerSolicitudesPendientes.UseVisualStyleBackColor = false;
            btnVerSolicitudesPendientes.Click += btnVerSolicitudesPendientes_Click;
            // 
            // btnAprobarSolicitud
            // 
            btnAprobarSolicitud.BackColor = Color.ForestGreen;
            btnAprobarSolicitud.FlatStyle = FlatStyle.Flat;
            btnAprobarSolicitud.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAprobarSolicitud.ForeColor = Color.White;
            btnAprobarSolicitud.Location = new Point(425, 72);
            btnAprobarSolicitud.Name = "btnAprobarSolicitud";
            btnAprobarSolicitud.Size = new Size(195, 38);
            btnAprobarSolicitud.TabIndex = 6;
            btnAprobarSolicitud.Text = "✅ Aprobar Solicitud";
            btnAprobarSolicitud.UseVisualStyleBackColor = false;
            btnAprobarSolicitud.Visible = false;
            btnAprobarSolicitud.Click += btnAprobarSolicitud_Click;
            // 
            // btnRechazarSolicitud
            // 
            btnRechazarSolicitud.BackColor = Color.Crimson;
            btnRechazarSolicitud.FlatStyle = FlatStyle.Flat;
            btnRechazarSolicitud.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRechazarSolicitud.ForeColor = Color.White;
            btnRechazarSolicitud.Location = new Point(630, 72);
            btnRechazarSolicitud.Name = "btnRechazarSolicitud";
            btnRechazarSolicitud.Size = new Size(195, 38);
            btnRechazarSolicitud.TabIndex = 7;
            btnRechazarSolicitud.Text = "❌ Rechazar";
            btnRechazarSolicitud.UseVisualStyleBackColor = false;
            btnRechazarSolicitud.Visible = false;
            btnRechazarSolicitud.Click += btnRechazarSolicitud_Click;
            // 
            // lblTituloGrilla
            // 
            lblTituloGrilla.AutoSize = true;
            lblTituloGrilla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloGrilla.Location = new Point(20, 343);
            lblTituloGrilla.Name = "lblTituloGrilla";
            lblTituloGrilla.Size = new Size(215, 23);
            lblTituloGrilla.TabIndex = 3;
            lblTituloGrilla.Text = "Resultados de la Consulta:";
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = Color.WhiteSmoke;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(20, 373);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(840, 230);
            dgvResultados.TabIndex = 4;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(540, 615);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(140, 38);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "⬅️ Volver";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnCerrarSesionAdmin
            // 
            btnCerrarSesionAdmin.BackColor = Color.Crimson;
            btnCerrarSesionAdmin.FlatStyle = FlatStyle.Flat;
            btnCerrarSesionAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrarSesionAdmin.ForeColor = Color.White;
            btnCerrarSesionAdmin.Location = new Point(690, 615);
            btnCerrarSesionAdmin.Name = "btnCerrarSesionAdmin";
            btnCerrarSesionAdmin.Size = new Size(170, 38);
            btnCerrarSesionAdmin.TabIndex = 6;
            btnCerrarSesionAdmin.Text = "🚪 Cerrar Sesión";
            btnCerrarSesionAdmin.UseVisualStyleBackColor = false;
            btnCerrarSesionAdmin.Click += btnCerrarSesionAdmin_Click;
            // 
            // FormGestionAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 670);
            Controls.Add(btnCerrarSesionAdmin);
            Controls.Add(btnCerrar);
            Controls.Add(dgvResultados);
            Controls.Add(lblTituloGrilla);
            Controls.Add(grpListados);
            Controls.Add(grpBusqueda);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGestionAdmin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Panel de Administración - Gestión y Consultas";
            Load += FormGestionAdmin_Load;
            grpBusqueda.ResumeLayout(false);
            grpBusqueda.PerformLayout();
            grpListados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private GroupBox grpBusqueda;
        private Label lblNombreUsuario;
        private TextBox txtNombreUsuario;
        private Button btnBuscar;
        private Label lblInfoUsuario;
        private Button btnBajaLogica;
        private Button btnActivar;
        private Label lblMensajeAccion;
        private GroupBox grpListados;
        private Button btnVerPacientes;
        private Button btnVerMedicosUsuarios;
        private Button btnVerUsuarios;
        private Button btnVerEspecialidades;
        private Button btnVerDetallesAtencion;
        private Button btnVerSolicitudesPendientes;
        private Button btnAprobarSolicitud;
        private Button btnRechazarSolicitud;
        private Label lblTituloGrilla;
        private DataGridView dgvResultados;
        private Button btnCerrar;
        private Button btnCerrarSesionAdmin;
    }
}
