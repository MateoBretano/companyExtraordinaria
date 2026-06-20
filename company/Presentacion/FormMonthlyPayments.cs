using System;
using System.Windows.Forms;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormMonthlyPayments : Form
    {
        private MonthlyPaymentdom monthlyPaymentdom;

        public FormMonthlyPayments()
        {
            InitializeComponent();
            monthlyPaymentdom = new MonthlyPaymentdom();
        }

        private void FormMonthlyPayments_Load(object sender, EventArgs e)
        {
            CargarAnios();
            CargarMeses();
        }

        private void CargarAnios()
        {
            cmbYear.Items.Clear();

            int currentYear = DateTime.Today.Year;

            for (int year = currentYear; year >= currentYear - 10; year--)
                cmbYear.Items.Add(year);

            cmbYear.SelectedItem = currentYear;
        }

        private void CargarMeses()
        {
            cmbMonth.Items.Clear();

            cmbMonth.Items.Add(new MesItem(1, "Enero"));
            cmbMonth.Items.Add(new MesItem(2, "Febrero"));
            cmbMonth.Items.Add(new MesItem(3, "Marzo"));
            cmbMonth.Items.Add(new MesItem(4, "Abril"));
            cmbMonth.Items.Add(new MesItem(5, "Mayo"));
            cmbMonth.Items.Add(new MesItem(6, "Junio"));
            cmbMonth.Items.Add(new MesItem(7, "Julio"));
            cmbMonth.Items.Add(new MesItem(8, "Agosto"));
            cmbMonth.Items.Add(new MesItem(9, "Septiembre"));
            cmbMonth.Items.Add(new MesItem(10, "Octubre"));
            cmbMonth.Items.Add(new MesItem(11, "Noviembre"));
            cmbMonth.Items.Add(new MesItem(12, "Diciembre"));

            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
        }

        private bool ValidarSeleccion()
        {
            if (cmbYear.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un año.");
                cmbYear.Focus();
                return false;
            }

            if (cmbMonth.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un mes.");
                cmbMonth.Focus();
                return false;
            }

            return true;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!ValidarSeleccion())
                return;

            int year = Convert.ToInt32(cmbYear.SelectedItem);
            MesItem mes = cmbMonth.SelectedItem as MesItem;

            if (mes == null)
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Deseas generar las nóminas de " + mes.Nombre + " de " + year + "?",
                "Confirmar generación",
                MessageBoxButtons.YesNo
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int generadas = monthlyPaymentdom.GenerarNominas(year, mes.Numero);

                if (generadas > 0)
                    MessageBox.Show("Nóminas generadas correctamente. Total: " + generadas);
                else
                    MessageBox.Show("No se generó ninguna nómina porque no había empleados activos en ese mes.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar nóminas: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class MesItem
        {
            public int Numero { get; set; }
            public string Nombre { get; set; }

            public MesItem(int numero, string nombre)
            {
                Numero = numero;
                Nombre = nombre;
            }

            public override string ToString()
            {
                return Nombre;
            }
        }
    }
}