using System;
using System.Linq;
using System.Windows.Forms;
using DentalClinicOrm.Entities;
using DentalClinicOrm.Services;

namespace DentalClinicOrm
{
    public partial class FormCitas : Form
    {
        private readonly PacienteService pacienteService = new PacienteService();
        private readonly DentistaService dentistaService = new DentistaService();
        private readonly MotivoService motivoService = new MotivoService();
        private readonly CitaService citaService = new CitaService();

        public FormCitas()
        {
            InitializeComponent();
            Load += FormCitas_Load;
        }

        private void FormCitas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarTabla();
            dtpHora.ShowUpDown = true;
        }

        private void CargarCombos()
        {
            cmbPaciente.DataSource = pacienteService.GetAll();
            cmbPaciente.DisplayMember = "Nombre";
            cmbPaciente.ValueMember = "Id";

            cmbDentista.DataSource = dentistaService.GetAll();
            cmbDentista.DisplayMember = "Nombre";
            cmbDentista.ValueMember = "Id";

            cmbMotivo.DataSource = motivoService.GetAll();
            cmbMotivo.DisplayMember = "Nombre";
            cmbMotivo.ValueMember = "Id";
        }

        private void CargarTabla()
        {
            dgvCitas.DataSource = citaService.GetAll()
                .Select(c => new
                {
                    c.Id,
                    Paciente = c.Paciente.Nombre,
                    Dentista = c.Dentista.Nombre,
                    Motivo = c.Motivo.Nombre,
                    Fecha = c.FechaHora.ToShortDateString(),
                    Hora = c.FechaHora.ToShortTimeString(),
                    c.DuracionMinutos,
                    Estado = c.Estado
                })
                .ToList();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CargarCombos();

            if (cmbPaciente.Items.Count > 0)
                cmbPaciente.SelectedIndex = 0;

            if (cmbDentista.Items.Count > 0)
                cmbDentista.SelectedIndex = 0;

            if (cmbMotivo.Items.Count > 0)
                cmbMotivo.SelectedIndex = 0;

            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = DateTime.Now;
            numDuracion.Value = 30;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPaciente.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un paciente.");
                    return;
                }

                if (cmbDentista.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un dentista.");
                    return;
                }

                if (cmbMotivo.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un motivo.");
                    return;
                }


                int motivoId = Convert.ToInt32(cmbMotivo.SelectedValue);
                Motivo motivo = motivoService.Get(motivoId);

                if (motivo == null)
                {
                    MessageBox.Show("Motivo inválido.");
                    return;
                }


                if (numDuracion.Value < motivo.DuracionMinimaMinutos)
                {
                    MessageBox.Show(
                        $"La duración mínima para '{motivo.Nombre}' es de {motivo.DuracionMinimaMinutos} minutos.",
                        "Duración insuficiente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    numDuracion.Value = motivo.DuracionMinimaMinutos;
                    return;
                }

                var cita = new Cita
                {
                    PacienteId = Convert.ToInt32(cmbPaciente.SelectedValue),
                    DentistaId = Convert.ToInt32(cmbDentista.SelectedValue),
                    MotivoId = motivoId,
                    FechaHora = dtpFecha.Value.Date + dtpHora.Value.TimeOfDay,
                    DuracionMinutos = (int)numDuracion.Value
                };

                string mensaje;

                if (citaService.Add(cita, out mensaje))
                {
                    MessageBox.Show("✔ " + mensaje);
                    CargarTabla();
                    btnNuevo_Click(null, null);
                }
                else
                {
                    MessageBox.Show("⚠ " + mensaje);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una cita.");
                return;
            }

            int id = (int)dgvCitas.SelectedRows[0].Cells["Id"].Value;

            if (MessageBox.Show("¿Eliminar cita?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if (citaService.Delete(id))
            {
                MessageBox.Show("Cita eliminada correctamente.");
                CargarTabla();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}





