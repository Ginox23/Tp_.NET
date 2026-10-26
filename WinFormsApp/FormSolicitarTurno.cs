using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DTOs;

namespace WinFormsApp
{
    public partial class FormSolicitarTurno : Form
    {
        public FormSolicitarTurno()
        {
            InitializeComponent();
        }

        private async void FormSolicitarTurno_Load(object sender, EventArgs e)
        {
            // 1. Configurar fecha y cargar opciones de horas
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Format = DateTimePickerFormat.Short;
            CargarHorariosDisponibles();

            // 2. Cargar especialidades desde la API
            await CargarEspecialidadesAsync();
        }

        private void CargarHorariosDisponibles()
        {
            List<string> horarios = new List<string>();
            // Genera horas de 08:00 a 19:45 cada 15 minutos (para finalizar a las 20:00)
            for (int hora = 8; hora <= 19; hora++)
            {
                horarios.Add($"{hora:D2}:00");
                horarios.Add($"{hora:D2}:15");
                horarios.Add($"{hora:D2}:30");
                horarios.Add($"{hora:D2}:45");
            }
            cmbHora.DataSource = horarios;
            cmbHora.SelectedIndex = -1; // Dejar vacia la selecciÃ³n inicial
        }

        private async Task CargarEspecialidadesAsync()
        {
            // Desvincular temporalmente para evitar ejecuciones automÃ¡ticas al asignar el DataSource
            cmbEspecialidades.SelectedIndexChanged -= cmbEspecialidades_SelectedIndexChanged;

            var especialidades = await ApiClient.ObtenerEspecialidadesAsync();

            if (especialidades != null && especialidades.Count > 0)
            {
                cmbEspecialidades.DisplayMember = "NombreEspecialidad";
                cmbEspecialidades.ValueMember = "IdEspecialidad";
                cmbEspecialidades.DataSource = especialidades;

                // Dejar ambos combos vacÃ­os al iniciar
                cmbEspecialidades.SelectedIndex = -1;
                cmbMedicos.DataSource = null;
                cmbMedicos.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("No se pudieron cargar las especialidades desde la API.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Reenganchar el evento para las selecciones del usuario
            cmbEspecialidades.SelectedIndexChanged += cmbEspecialidades_SelectedIndexChanged;
        }

        private async void cmbEspecialidades_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Limpiar siempre el combo de mÃ©dicos al cambiar de especialidad
            cmbMedicos.DataSource = null;

            if (cmbEspecialidades.SelectedIndex == -1 || cmbEspecialidades.SelectedValue == null)
                return;

            int especialidadId = 0;

            if (cmbEspecialidades.SelectedValue is int idInt)
            {
                especialidadId = idInt;
            }
            else if (cmbEspecialidades.SelectedValue is EspecialidadDTO esp)
            {
                especialidadId = esp.IdEspecialidad;
            }

            if (especialidadId > 0)
            {
                var medicos = await ApiClient.ObtenerMedicosPorEspecialidadAsync(especialidadId);

                if (medicos != null && medicos.Count > 0)
                {
                    cmbMedicos.DisplayMember = "NombreCompleto";
                    cmbMedicos.ValueMember = "NroMatricula";
                    cmbMedicos.DataSource = medicos;

                    // Forzar a que NO seleccione un mÃ©dico automÃ¡ticamente
                    cmbMedicos.SelectedIndex = -1;
                }
            }
        }

        private async void btnConfirmar_Click_1(object sender, EventArgs e)
        {
            // 1. Validar Especialidad
            if (cmbEspecialidades.SelectedValue == null || cmbEspecialidades.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione una especialidad.", "ValidaciÃ³n", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Obtener y validar la MatrÃ­cula del MÃ©dico (como string)
            string nroMatricula = cmbMedicos.SelectedValue?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(nroMatricula) || cmbMedicos.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione un mÃ©dico.", "ValidaciÃ³n", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Validar Horario
            if (cmbHora.SelectedItem == null || cmbHora.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione un horario.", "ValidaciÃ³n", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Combinar Fecha y Hora
            string[] horaPartes = cmbHora.SelectedItem.ToString()!.Split(':');
            int horas = int.Parse(horaPartes[0]);
            int minutos = int.Parse(horaPartes[1]);

            DateTime fechaHoraSeleccionada = dtpFecha.Value.Date.AddHours(horas).AddMinutes(minutos);

            // 5. Crear el DTO enviando NroMatricula como string
            var dto = new CrearTurnoDTO
            {
                IdPaciente = ApiClient.SesionActual?.IdUsuario ?? 0,
                NroMatricula = nroMatricula, 
                FechaHora = fechaHoraSeleccionada
            };

            btnConfirmar.Enabled = false;

            var (exito, mensaje) = await ApiClient.AgendarTurnoAsync(dto);

            btnConfirmar.Enabled = true;

            if (exito)
            {
                MessageBox.Show(mensaje, "Ã‰xito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(mensaje, "Error al agendar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}