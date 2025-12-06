using DentalClinicOrm.Entities;
using DentalClinicOrm.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DentalClinicOrm
{
    public partial class FormDentistas : Form
    {
        private readonly DentistaService dentistaService = new DentistaService();

        public FormDentistas()
        {
            InitializeComponent();
            Load += FormDentistas_Load;
        }

        private void FormDentistas_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            dgvDentistas.DataSource = dentistaService.GetAll()
                .Select(d => new
                {
                    d.Id,
                    d.Nombre
                })
                .ToList();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del dentista.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtId.Text)) // Nuevo
            {
                Dentista d = new Dentista { Nombre = txtNombre.Text.Trim() };
                dentistaService.Add(d);
                MessageBox.Show("Dentista registrado.");
            }
            else // Actualizar
            {
                Dentista d = new Dentista
                {
                    Id = Convert.ToInt32(txtId.Text),
                    Nombre = txtNombre.Text.Trim()
                };

                dentistaService.Update(d);
                MessageBox.Show("Dentista actualizado.");
            }

            CargarTabla();
            btnNuevo_Click(null, null);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un dentista de la tabla.");
                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            if (MessageBox.Show("¿Eliminar dentista?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            dentistaService.Delete(id);
            MessageBox.Show("Dentista eliminado.");

            CargarTabla();
            btnNuevo_Click(null, null);
        }

        private void dgvDentistas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvDentistas.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNombre.Text = dgvDentistas.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}





