using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormReporteLiquidacion : Form
    {
        private List<MedicoDTO> _medicos = new();
        private ReporteLiquidacionDTO? _reporte;

        // Fuentes a nivel de formulario para evitar que GDI+ las elimine durante la previsualización
        private readonly Font _fontHeader = new("Segoe UI", 13, FontStyle.Bold);
        private readonly Font _fontSub = new("Segoe UI", 10, FontStyle.Regular);
        private readonly Font _fontTh = new("Segoe UI", 9, FontStyle.Bold);
        private readonly Font _fontTd = new("Segoe UI", 8, FontStyle.Regular);
        private readonly Font _fontTotal = new("Segoe UI", 10, FontStyle.Bold);

        public FormReporteLiquidacion()
        {
            InitializeComponent();
        }

        private async void FormReporteLiquidacion_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today.AddDays(15);

            await CargarComboMedicosAsync();
            await CargarReporteAsync();
        }

        private async Task CargarComboMedicosAsync()
        {
            try
            {
                var sesion = ApiClient.SesionActual;
                var listaMedicos = await ApiClient.ObtenerTodosLosMedicosAsync();
                _medicos = listaMedicos;

                var items = new List<KeyValuePair<string, string>>();

                if (sesion != null && sesion.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    items.Add(new KeyValuePair<string, string>("TODOS", "-- Todos los Profesionales --"));
                }

                foreach (var m in _medicos)
                {
                    items.Add(new KeyValuePair<string, string>(m.NroMatricula, $"{m.NombreMedico} {m.ApellidoMedico} ({m.NombreEspecialidad})"));
                }

                cmbMedicos.DataSource = items;
                cmbMedicos.DisplayMember = "Value";
                cmbMedicos.ValueMember = "Key";

                if (sesion != null && sesion.Rol.Equals("MEDICO", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(sesion.IdentificadorEspecifico))
                {
                    cmbMedicos.SelectedValue = sesion.IdentificadorEspecifico;
                    cmbMedicos.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar lista de médicos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarReporteAsync()
        {
            string? matricula = cmbMedicos.SelectedValue?.ToString();
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            btnFiltrar.Enabled = false;
            btnImprimir.Enabled = false;

            try
            {
                _reporte = await ApiClient.ObtenerReporteLiquidacionAsync(matricula, desde, hasta);

                if (_reporte != null)
                {
                    var atencionesValidas = _reporte.Atenciones.Where(a => a.Detalles.Count > 0).ToList();

                    lblTotalAtenciones.Text = $"ATENCIONES: {atencionesValidas.Count}";
                    lblTotalPrestaciones.Text = $"PRESTACIONES: {_reporte.TotalPrestaciones}";
                    lblTotalFacturado.Text = $"TOTAL: {_reporte.MontoTotalFacturado:C2}";

                    dgvLiquidacion.DataSource = null;
                    dgvLiquidacion.DataSource = atencionesValidas.Select(a => new
                    {
                        Fecha = a.FechaAtencion.ToString("dd/MM/yyyy"),
                        Hora = a.HoraAtencion,
                        Médico = a.MedicoNombre,
                        Matrícula = a.NroMatricula,
                        Especialidad = a.Especialidad,
                        Paciente = a.PacienteNombre,
                        DNI = a.PacienteDni,
                        Estado = a.Estado,
                        Prestaciones = string.Join("; ", a.Detalles.Select(d => $"{d.Descripcion} (x{d.Cantidad})")),
                        Total = a.TotalAtencion.ToString("C2")
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al liquidar prestaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnFiltrar.Enabled = true;
                btnImprimir.Enabled = true;
            }
        }

        private async void btnFiltrar_Click(object sender, EventArgs e)
        {
            await CargarReporteAsync();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (_reporte == null || _reporte.Atenciones.Count == 0)
            {
                MessageBox.Show("No hay datos para imprimir en el período seleccionado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string html = GenerarHtmlReporte();
                string tempFile = Path.Combine(Path.GetTempPath(), $"Reporte_Liquidacion_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                File.WriteAllText(tempFile, html, Encoding.UTF8);

                var psi = new ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                // Fallback directo a diálogo de impresión en caso de conflicto con el navegador
                try
                {
                    using var fallbackDoc = new PrintDocument();
                    fallbackDoc.PrintPage += PrintDocument_PrintPage;
                    using var printDlg = new PrintDialog
                    {
                        Document = fallbackDoc,
                        UseEXDialog = true
                    };
                    if (printDlg.ShowDialog(this) == DialogResult.OK)
                    {
                        fallbackDoc.Print();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al generar el reporte para imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GenerarHtmlReporte()
        {
            if (_reporte == null) return string.Empty;

            var atencionesValidas = _reporte.Atenciones.Where(a => a.Detalles.Count > 0).ToList();
            string profesionalNombre = _reporte.MedicoNombre ?? cmbMedicos.Text;
            if (string.IsNullOrWhiteSpace(profesionalNombre) || profesionalNombre.StartsWith("--"))
            {
                profesionalNombre = "Todos los profesionales";
            }

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"es\">");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset=\"utf-8\" />");
            sb.AppendLine("    <title>Liquidación Oficial de Prestaciones y Atenciones Médicas</title>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        * { box-sizing: border-box; }");
            sb.AppendLine("        body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; margin: 0; padding: 24px; color: #212529; background-color: #fff; line-height: 1.4; }");
            sb.AppendLine("        .header { text-align: center; border-bottom: 1px solid #dee2e6; padding-bottom: 16px; margin-bottom: 24px; }");
            sb.AppendLine("        .header h3 { margin: 0 0 6px 0; font-size: 20px; font-weight: 700; color: #212529; }");
            sb.AppendLine("        .header h5 { margin: 0 0 8px 0; font-size: 15px; font-weight: 600; color: #495057; }");
            sb.AppendLine("        .header p { margin: 0; font-size: 13px; color: #6c757d; }");
            sb.AppendLine("        .header p strong { color: #212529; }");
            sb.AppendLine("        .kpi-row { display: flex; flex-direction: row; gap: 16px; margin-bottom: 24px; }");
            sb.AppendLine("        .kpi-card { flex: 1; padding: 14px 18px; border: 1px solid #dee2e6; border-radius: 6px; background-color: #fff; box-shadow: 0 1px 3px rgba(0,0,0,0.05); }");
            sb.AppendLine("        .kpi-primary { border-left: 5px solid #0d6efd; }");
            sb.AppendLine("        .kpi-info { border-left: 5px solid #0dcaf0; }");
            sb.AppendLine("        .kpi-success { border-left: 5px solid #198754; }");
            sb.AppendLine("        .kpi-title { font-size: 11px; text-transform: uppercase; font-weight: 700; color: #6c757d; margin-bottom: 4px; }");
            sb.AppendLine("        .kpi-value { font-size: 24px; font-weight: 800; }");
            sb.AppendLine("        .text-primary { color: #0d6efd; }");
            sb.AppendLine("        .text-info { color: #0aa2c0; }");
            sb.AppendLine("        .text-success { color: #198754; }");
            sb.AppendLine("        .card-table { border: 1px solid #dee2e6; border-radius: 6px; overflow: hidden; margin-bottom: 20px; }");
            sb.AppendLine("        .card-header { background-color: #212529; color: #fff; padding: 10px 16px; display: flex; justify-content: space-between; align-items: center; }");
            sb.AppendLine("        .card-header h5 { margin: 0; font-size: 14px; font-weight: 700; display: flex; align-items: center; gap: 8px; }");
            sb.AppendLine("        .badge-count { background-color: #0d6efd; color: #fff; font-size: 11px; font-weight: 700; padding: 3px 10px; border-radius: 20px; }");
            sb.AppendLine("        table { width: 100%; border-collapse: collapse; font-size: 13px; }");
            sb.AppendLine("        th { background-color: #f8f9fa; color: #495057; font-weight: 700; padding: 10px 12px; border-bottom: 2px solid #dee2e6; text-align: left; }");
            sb.AppendLine("        td { padding: 10px 12px; border-bottom: 1px solid #dee2e6; vertical-align: top; }");
            sb.AppendLine("        .badge { display: inline-block; padding: 4px 8px; font-size: 11px; font-weight: 700; border-radius: 4px; text-align: center; }");
            sb.AppendLine("        .badge-success { background-color: #198754; color: #fff; }");
            sb.AppendLine("        .badge-danger { background-color: #dc3545; color: #fff; }");
            sb.AppendLine("        .badge-warning { background-color: #ffc107; color: #000; }");
            sb.AppendLine("        .prestaciones-list { list-style: none; padding: 0; margin: 0; font-size: 12px; }");
            sb.AppendLine("        .prestacion-item { display: flex; justify-content: space-between; border-bottom: 1px dotted #dee2e6; padding: 3px 0; }");
            sb.AppendLine("        .prestacion-item:last-child { border-bottom: none; }");
            sb.AppendLine("        .subtotal { text-align: right; font-weight: 700; font-size: 14px; color: #0d6efd; white-space: nowrap; }");
            sb.AppendLine("        .tfoot-row { background-color: #cfe2ff; color: #084298; font-weight: 800; font-size: 14px; }");
            sb.AppendLine("        .tfoot-row td { padding: 14px 12px; }");
            sb.AppendLine("        .tfoot-total { text-align: right; color: #198754; font-size: 18px; font-weight: 800; white-space: nowrap; }");
            sb.AppendLine("        @media print {");
            sb.AppendLine("            @page { margin: 1cm; size: auto; }");
            sb.AppendLine("            body { padding: 0; -webkit-print-color-adjust: exact !important; print-color-adjust: exact !important; }");
            sb.AppendLine("            .kpi-row { display: flex !important; flex-direction: row !important; }");
            sb.AppendLine("            .kpi-card { border: 1px solid #ddd !important; }");
            sb.AppendLine("            .card-header { background-color: #212529 !important; color: #fff !important; }");
            sb.AppendLine("            .tfoot-row { background-color: #cfe2ff !important; color: #084298 !important; }");
            sb.AppendLine("        }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("    <div class=\"header\">");
            sb.AppendLine("        <h3>🏥 Centro de Salud - Sistema de Gestión Médica</h3>");
            sb.AppendLine("        <h5>Liquidación Oficial de Prestaciones y Atenciones Médicas</h5>");
            sb.AppendLine($"        <p>Profesional: <strong>{profesionalNombre}</strong> | Período: {dtpDesde.Value:dd/MM/yyyy} al {dtpHasta.Value:dd/MM/yyyy} | Emisión: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class=\"kpi-row\">");
            sb.AppendLine("        <div class=\"kpi-card kpi-primary\">");
            sb.AppendLine("            <div class=\"kpi-title\">Atenciones Registradas</div>");
            sb.AppendLine($"            <div class=\"kpi-value text-primary\">{_reporte.TotalAtenciones}</div>");
            sb.AppendLine("        </div>");
            sb.AppendLine("        <div class=\"kpi-card kpi-info\">");
            sb.AppendLine("            <div class=\"kpi-title\">Prestaciones Realizadas</div>");
            sb.AppendLine($"            <div class=\"kpi-value text-info\">{_reporte.TotalPrestaciones}</div>");
            sb.AppendLine("        </div>");
            sb.AppendLine("        <div class=\"kpi-card kpi-success\">");
            sb.AppendLine("            <div class=\"kpi-title\">Total Facturado Liquidado</div>");
            sb.AppendLine($"            <div class=\"kpi-value text-success\">{_reporte.MontoTotalFacturado:C2}</div>");
            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class=\"card-table\">");
            sb.AppendLine("        <div class=\"card-header\">");
            sb.AppendLine("            <h5>📄 Detalle de Atenciones y Prestaciones Facturadas</h5>");
            sb.AppendLine($"            <span class=\"badge-count\">{atencionesValidas.Count} atenciones</span>");
            sb.AppendLine("        </div>");
            sb.AppendLine("        <table>");
            sb.AppendLine("            <thead>");
            sb.AppendLine("                <tr>");
            sb.AppendLine("                    <th style=\"width: 14%;\">Fecha / Hora</th>");
            sb.AppendLine("                    <th style=\"width: 20%;\">Médico</th>");
            sb.AppendLine("                    <th style=\"width: 18%;\">Paciente / DNI</th>");
            sb.AppendLine("                    <th style=\"width: 12%;\">Estado</th>");
            sb.AppendLine("                    <th style=\"width: 23%;\">Desglose de Prestaciones (`DetalleAtencion`)</th>");
            sb.AppendLine("                    <th style=\"width: 13%; text-align: right;\">Subtotal Atención</th>");
            sb.AppendLine("                </tr>");
            sb.AppendLine("            </thead>");
            sb.AppendLine("            <tbody>");

            foreach (var at in atencionesValidas)
            {
                string badgeClass = at.Estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase) ? "badge-success" :
                                    at.Estado.Equals("CANCELADA", StringComparison.OrdinalIgnoreCase) ? "badge-danger" : "badge-warning";

                sb.AppendLine("                <tr>");
                sb.AppendLine($"                    <td><strong>{at.FechaAtencion:dd/MM/yyyy}</strong><br/><small style=\"color:#6c757d;\">{at.HoraAtencion} hs</small></td>");
                sb.AppendLine($"                    <td><strong>{at.MedicoNombre}</strong><br/><small style=\"color:#6c757d;\">Mat: {at.NroMatricula} ({at.Especialidad})</small></td>");
                sb.AppendLine($"                    <td><strong>{at.PacienteNombre}</strong><br/><small style=\"color:#6c757d;\">DNI: {at.PacienteDni}</small></td>");
                sb.AppendLine($"                    <td><span class=\"badge {badgeClass}\">{at.Estado}</span></td>");
                sb.AppendLine("                    <td>");
                sb.AppendLine("                        <ul class=\"prestaciones-list\">");
                foreach (var d in at.Detalles)
                {
                    sb.AppendLine($"                            <li class=\"prestacion-item\"><span>• {d.Descripcion} (x{d.Cantidad})</span><span style=\"font-weight:700;\">{d.Subtotal:C2}</span></li>");
                }
                sb.AppendLine("                        </ul>");
                sb.AppendLine("                    </td>");
                sb.AppendLine($"                    <td class=\"subtotal\">{at.TotalAtencion:C2}</td>");
                sb.AppendLine("                </tr>");
            }

            sb.AppendLine("            </tbody>");
            sb.AppendLine("            <tfoot>");
            sb.AppendLine("                <tr class=\"tfoot-row\">");
            sb.AppendLine("                    <td colspan=\"5\" style=\"text-align: right; text-transform: uppercase;\">TOTAL GENERAL FACTURADO:</td>");
            sb.AppendLine($"                    <td class=\"tfoot-total\">{_reporte.MontoTotalFacturado:C2}</td>");
            sb.AppendLine("                </tr>");
            sb.AppendLine("            </tfoot>");
            sb.AppendLine("        </table>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <script>");
            sb.AppendLine("        window.addEventListener('load', function() {");
            sb.AppendLine("            setTimeout(function() {");
            sb.AppendLine("                window.print();");
            sb.AppendLine("            }, 250);");
            sb.AppendLine("        });");
            sb.AppendLine("    </script>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics? g = e.Graphics;
            if (g == null) return;

            int leftMargin = e.MarginBounds.Left > 0 ? e.MarginBounds.Left : 50;
            int topMargin = e.MarginBounds.Top > 0 ? e.MarginBounds.Top : 50;
            int rightMargin = e.MarginBounds.Right > leftMargin + 100 ? e.MarginBounds.Right : 750;
            int currentY = topMargin;

            // Encabezado
            g.DrawString("CENTRO DE SALUD - SISTEMA DE GESTION MEDICA", _fontHeader, Brushes.Black, leftMargin, currentY);
            currentY += 28;
            g.DrawString($"Liquidación de Prestaciones Médicas - Profesional: {_reporte?.MedicoNombre ?? "General"}", _fontSub, Brushes.Black, leftMargin, currentY);
            currentY += 20;
            g.DrawString($"Período: {dtpDesde.Value:dd/MM/yyyy} al {dtpHasta.Value:dd/MM/yyyy} | Emisión: {DateTime.Now:dd/MM/yyyy HH:mm}", _fontTd, Brushes.DarkSlateGray, leftMargin, currentY);
            currentY += 24;

            // Línea separadora
            g.DrawLine(Pens.Black, leftMargin, currentY, rightMargin, currentY);
            currentY += 10;

            // Tabla encabezado
            g.DrawString("Fecha", _fontTh, Brushes.Black, leftMargin, currentY);
            g.DrawString("Paciente", _fontTh, Brushes.Black, leftMargin + 85, currentY);
            g.DrawString("Médico / Especialidad", _fontTh, Brushes.Black, leftMargin + 230, currentY);
            g.DrawString("Prestaciones", _fontTh, Brushes.Black, leftMargin + 380, currentY);
            g.DrawString("Subtotal", _fontTh, Brushes.Black, rightMargin - 75, currentY);
            currentY += 20;
            g.DrawLine(Pens.Gray, leftMargin, currentY, rightMargin, currentY);
            currentY += 8;

            if (_reporte != null)
            {
                var atencionesConDetalle = _reporte.Atenciones.Where(a => a.Detalles.Count > 0).ToList();

                foreach (var at in atencionesConDetalle)
                {
                    g.DrawString($"{at.FechaAtencion:dd/MM/yy} {at.HoraAtencion}", _fontTd, Brushes.Black, leftMargin, currentY);

                    string paciente = at.PacienteNombre ?? string.Empty;
                    if (paciente.Length > 20) paciente = paciente.Substring(0, 18) + "..";
                    g.DrawString(paciente, _fontTd, Brushes.Black, leftMargin + 85, currentY);

                    string medico = $"{at.MedicoNombre ?? string.Empty} ({at.Especialidad ?? string.Empty})";
                    if (medico.Length > 22) medico = medico.Substring(0, 20) + "..";
                    g.DrawString(medico, _fontTd, Brushes.Black, leftMargin + 230, currentY);

                    string prest = string.Join(", ", at.Detalles.Select(d => d.Descripcion ?? string.Empty));
                    if (prest.Length > 26) prest = prest.Substring(0, 24) + "..";
                    g.DrawString(prest, _fontTd, Brushes.Black, leftMargin + 380, currentY);

                    g.DrawString($"{at.TotalAtencion:C2}", _fontTd, Brushes.Black, rightMargin - 75, currentY);
                    currentY += 20;

                    if (currentY > e.MarginBounds.Bottom - 60)
                    {
                        e.HasMorePages = false;
                        break;
                    }
                }

                currentY += 15;
                g.DrawLine(Pens.Black, leftMargin, currentY, rightMargin, currentY);
                currentY += 10;

                g.DrawString($"TOTAL LIQUIDADO: {_reporte.MontoTotalFacturado:C2} ({atencionesConDetalle.Count} atenciones)", _fontTotal, Brushes.DarkGreen, leftMargin + 220, currentY);
            }
        }
    }
}
