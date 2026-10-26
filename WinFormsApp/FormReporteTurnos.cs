using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormReporteTurnos : Form
    {
        private ReporteEstadisticasDTO? _reporte;

        // Fuentes a nivel de formulario para evitar recreaciones constantes en GDI+
        private readonly Font _fontTitulo = new("Segoe UI", 12, FontStyle.Bold);
        private readonly Font _fontEtiqueta = new("Segoe UI", 9, FontStyle.Regular);
        private readonly Font _fontAviso = new("Segoe UI", 12, FontStyle.Italic);

        private readonly Color[] _coloresTorta = new[]
        {
            Color.FromArgb(78, 115, 223),
            Color.FromArgb(28, 200, 138),
            Color.FromArgb(54, 185, 204),
            Color.FromArgb(246, 194, 62),
            Color.FromArgb(231, 74, 59),
            Color.FromArgb(133, 135, 150),
            Color.FromArgb(111, 66, 193),
            Color.FromArgb(253, 126, 20)
        };

        public FormReporteTurnos()
        {
            InitializeComponent();
        }

        private async void FormReporteTurnos_Load(object sender, EventArgs e)
        {
            if (!ApiClient.SesionActual?.Rol?.Equals("ADMIN", StringComparison.OrdinalIgnoreCase) == true)
            {
                MessageBox.Show("Acceso denegado. Este reporte gráfico está reservado únicamente para el Administrador.", "Acceso Restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today.AddDays(15);
            await CargarReporteAsync();
        }

        private async Task CargarReporteAsync(bool usarFiltroFechas = true)
        {
            DateTime? desde = usarFiltroFechas ? dtpDesde.Value.Date : null;
            DateTime? hasta = usarFiltroFechas ? dtpHasta.Value.Date : null;

            btnFiltrar.Enabled = false;
            btnTodos.Enabled = false;

            try
            {
                _reporte = await ApiClient.ObtenerReporteEstadisticasAsync(desde, hasta);

                if (_reporte != null)
                {
                    lblTotal.Text = $"TOTAL TURNOS: {_reporte.TotalTurnos}";
                    lblConfirmados.Text = $"CONFIRMADOS: {_reporte.Confirmados}";
                    lblPendientes.Text = $"PENDIENTES: {_reporte.Pendientes}";
                    lblCancelados.Text = $"CANCELADOS: {_reporte.Cancelados}";

                    dgvDesglose.DataSource = null;
                    dgvDesglose.DataSource = _reporte.PorEspecialidad.Select(x => new
                    {
                        Especialidad = x.Etiqueta,
                        Turnos = x.Cantidad,
                        Participación = $"{x.Porcentaje}%"
                    }).ToList();

                    pnlGrafico.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnFiltrar.Enabled = true;
                btnTodos.Enabled = true;
            }
        }

        private async void btnFiltrar_Click(object sender, EventArgs e)
        {
            await CargarReporteAsync(true);
        }

        private async void btnTodos_Click(object sender, EventArgs e)
        {
            await CargarReporteAsync(false);
        }

        private void pnlGrafico_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (_reporte == null || _reporte.TotalTurnos == 0)
            {
                g.DrawString("No hay datos de turnos en el período seleccionado para graficar.",
                    _fontAviso, Brushes.Gray, new PointF(20, 20));
                return;
            }

            int w = pnlGrafico.ClientSize.Width;
            int h = pnlGrafico.ClientSize.Height;

            // --- GRÁFICO DE TORTA (POR ESPECIALIDAD) ---
            g.DrawString("Distribución por Especialidad", _fontTitulo, Brushes.Black, new PointF(20, 10));

            int diametro = Math.Min(h - 60, 240);
            if (diametro > 60)
            {
                Rectangle rectTorta = new Rectangle(40, 45, diametro, diametro);
                float startAngle = 0f;

                int baseLeyendaX = rectTorta.Right + 35;
                int leyendaY = 45;
                int maxPorColumna = Math.Max(5, (h - 70) / 28);

                for (int i = 0; i < _reporte.PorEspecialidad.Count; i++)
                {
                    var item = _reporte.PorEspecialidad[i];
                    float sweepAngle = (float)(item.Cantidad * 360.0 / _reporte.TotalTurnos);
                    if (sweepAngle <= 0) continue;

                    Color color = _coloresTorta[i % _coloresTorta.Length];
                    using var brush = new SolidBrush(color);
                    g.FillPie(brush, rectTorta, startAngle, sweepAngle);
                    g.DrawPie(Pens.White, rectTorta, startAngle, sweepAngle);

                    // Distribución en columnas para evitar cortes si hay muchas especialidades
                    int columna = i / maxPorColumna;
                    int fila = i % maxPorColumna;
                    int currentLeyendaX = baseLeyendaX + (columna * 260);
                    int currentLeyendaY = leyendaY + (fila * 28);

                    if (currentLeyendaX + 220 <= w && currentLeyendaY + 20 <= h)
                    {
                        g.FillRectangle(brush, currentLeyendaX, currentLeyendaY, 16, 16);
                        g.DrawRectangle(Pens.Black, currentLeyendaX, currentLeyendaY, 16, 16);
                        string textoLeyenda = $"{item.Etiqueta}: {item.Cantidad} turnos ({item.Porcentaje}%)";
                        g.DrawString(textoLeyenda, _fontEtiqueta, Brushes.Black, new PointF(currentLeyendaX + 24, currentLeyendaY));
                    }

                    startAngle += sweepAngle;
                }
            }
        }
    }
}
