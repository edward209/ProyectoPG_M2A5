using System;
using System.Windows.Forms;

namespace DentalClinicOrm
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnPacientes_Click(object sender, EventArgs e)
        {
            FormPacientes f = new FormPacientes();
            f.ShowDialog();
        }

        private void btnDentistas_Click(object sender, EventArgs e)
        {
            FormDentistas f = new FormDentistas();
            f.ShowDialog();
        }

        private void btnMotivos_Click(object sender, EventArgs e)
        {
            FormMotivos f = new FormMotivos();
            f.ShowDialog();
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            FormCitas f = new FormCitas();
            f.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}


