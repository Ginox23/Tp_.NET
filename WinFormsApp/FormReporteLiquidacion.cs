using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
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

            // Diálogo de opción para el usuario
            var respuesta = MessageBox.Show(
                "¿Desea abrir la Vista Previa antes de imprimir?\n\n" +
                "• Haga clic en 'Sí' para Vista Previa.\n" +
                "• Haga clic en 'No' para Imprimir / Guardar como PDF directamente.",
                "Imprimir / Generar PDF",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Cancel) return;

            try
            {
                using var printDoc = new PrintDocument();
                printDoc.PrintPage += PrintDocument_PrintPage;

                if (respuesta == DialogResult.Yes)
                {
                    using var preview = new PrintPreviewDialog
                    {
                        Document = printDoc,
                        Width = 950,
                        Height = 700,
                        StartPosition = FormStartPosition.CenterParent
                    };
                    preview.ShowDialog(this);
                }
                else
                {
                    using var printDlg = new PrintDialog
                    {
                        Document = printDoc,
                        UseEXDialog = true,
                        AllowSomePages = false,
                        AllowSelection = false
                    };

                    if (printDlg.ShowDialog(this) == DialogResult.OK)
                    {
                        printDoc.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback directo a PrintDialog si el visor de Windows tiene conflictos
                DialogResult fallback = MessageBox.Show(
                    "Ocurrió un problema con el visor: " + ex.Message + "\n\n¿Desea enviar a imprimir o Guardar como PDF directamente mediante el diálogo de Windows?",
                    "Aviso de Impresión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (fallback == DialogResult.Yes)
                {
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
                    catch (Exception exDirect)
                    {
                        MessageBox.Show("Error al imprimir: " + exDirect.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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
