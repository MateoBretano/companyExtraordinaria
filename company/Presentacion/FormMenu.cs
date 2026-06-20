using System;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnCountries_Click(object sender, EventArgs e)
        {
            FormCountries frm = new FormCountries();
            frm.ShowDialog();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            FormEmpleados frm = new FormEmpleados();
            frm.ShowDialog();
        }

        private void btnOffices_Click(object sender, EventArgs e)
        {
            FormOffices frm = new FormOffices();
            frm.ShowDialog();
        }

        private void btnPositions_Click(object sender, EventArgs e)
        {
            FormPositions frm = new FormPositions();
            frm.ShowDialog();
        }

        private void btnMonthlyPayments_Click(object sender, EventArgs e)
        {
            FormMonthlyPayments frm = new FormMonthlyPayments();
            frm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FormReportes frm = new FormReportes();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}