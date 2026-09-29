using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class FormTurnosMedico : Form
    {
        public FormTurnosMedico()
        {
            InitializeComponent();
        }

        private async void FormTurnosMedico_Load(object sender, EventArgs e)
        {
            var nroMatricula = ApiClient.SesionActual!.IdentificadorEspecifico!;

            var turnos = await ApiClient.ObtenerTurnosMedicoAsync(nroMatricula);

            dgvTurnos.DataSource = turnos.Select(t => new
            {
                Fecha = t.FechaAtencion.ToString("dd/MM/yyyy"),
                Hora = t.HoraAtencion,
                Paciente = $"{t.NombrePaciente} {t.ApellidoPaciente}",
                DNI = t.DniPaciente,
                NroIngreso = t.NroIngresoAtencion
            }).ToList();

            lblTitulo.Text = $"Mis Turnos ({turnos.Count} encontrados)";
        }
    }
}