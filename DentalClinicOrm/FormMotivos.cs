using DentalClinicOrm.Entities;
using DentalClinicOrm.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DentalClinicOrm
{
    public partial class FormMotivos : Form
    {
        private readonly MotivoService motivoService = new MotivoService();

        public FormMotivos()
        {
            InitializeComponent();
            Load += FormMotivos_Load;
        }

        private void FormMotivos_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            dgvMotivos.DataSource = motivoService.GetAll()
                .Select(m => new
                {
                    m.Id,
                    m.Nombre,
                    m.DuracionMinimaMinutos
                })
                .ToList();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtNombre.Text = "";
            numMinutos.Value = 1;
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del motivo.");
                return;
            }

            Motivo motivo = new Motivo
            {
                Nombre = txtNombre.Text.Trim(),
                DuracionMinimaMinutos = (int)numMinutos.Value
            };

            if (string.IsNullOrWhiteSpace(txtId.Text)) 
            {
                motivoService.Add(motivo);
                MessageBox.Show("Motivo registrado.");
            }
            else 
            {
                motivo.Id = Convert.ToInt32(txtId.Text);
                motivoService.Update(motivo);
                MessageBox.Show("Motivo actualizado.");
            }

            CargarTabla();
            btnNuevo_Click(null, null);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un motivo.");
                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            if (MessageBox.Show("¿Eliminar motivo?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            motivoService.Delete(id);
            MessageBox.Show("Motivo eliminado.");
            CargarTabla();
            btnNuevo_Click(null, null);
        }

        private void dgvMotivos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvMotivos.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNombre.Text = dgvMotivos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                numMinutos.Value = Convert.ToInt32(dgvMotivos.Rows[e.RowIndex].Cells["DuracionMinimaMinutos"].Value);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}




