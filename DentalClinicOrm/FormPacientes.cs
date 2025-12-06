using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DentalClinicOrm.Entities;
using DentalClinicOrm.Services;

namespace DentalClinicOrm
{
    public partial class FormPacientes : Form
    {
        private readonly PacienteService _service = new PacienteService();

        public FormPacientes()
        {
            InitializeComponent();
            CargarPacientes();
        }

        private void CargarPacientes()
        {
            dgvPacientes.DataSource = _service.GetAll();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtNombre.Clear();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            var paciente = new Paciente
            {
                Nombre = txtNombre.Text.Trim()
            };

            if (string.IsNullOrWhiteSpace(txtId.Text))
            {

                if (_service.Add(paciente))
                    MessageBox.Show("Paciente agregado.");
            }
            else
            {

                paciente.Id = int.Parse(txtId.Text);

                if (_service.Update(paciente))
                    MessageBox.Show("Paciente actualizado.");
            }

            CargarPacientes();
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvPacientes.Rows[e.RowIndex];

                txtId.Text = fila.Cells["Id"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un paciente.");
                return;
            }

            int id = int.Parse(txtId.Text);

            if (_service.Delete(id))
            {
                MessageBox.Show("Paciente eliminado.");
                CargarPacientes();
                btnNuevo_Click(null, null);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}


