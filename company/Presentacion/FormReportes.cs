using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.dominio;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormReportes : Form
    {
        private Reportdom reportdom;
        private Officedom officedom;
        private Empleadodom empleadodom;

        public FormReportes()
        {
            InitializeComponent();

            reportdom = new Reportdom();
            officedom = new Officedom();
            empleadodom = new Empleadodom();

            CargarTiposInforme();
            CargarOffices();
            CargarEmployees();
            PrepararInterfaz();
        }

        private void CargarTiposInforme()
        {
            comboReportType.Items.Clear();

            comboReportType.Items.Add("Nóminas de un mes");
            comboReportType.Items.Add("Nóminas de un empleado");
            comboReportType.Items.Add("Trienios por sede");
            comboReportType.Items.Add("Gasto por oficina en un mes");
            comboReportType.Items.Add("Gasto por país y mes");

            comboReportType.SelectedIndex = 0;
        }

        private void CargarOffices()
        {
            try
            {
                comboOffice.Items.Clear();
                comboOffice.Items.Add("Todas");

                List<Office> offices = officedom.LeerTodos();

                foreach (Office office in offices)
                    comboOffice.Items.Add(office);

                comboOffice.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar oficinas: " + ex.Message);
            }
        }

        private void CargarEmployees()
        {
            try
            {
                comboEmployee.Items.Clear();

                List<Empleado> employees = empleadodom.LeerTodos();

                foreach (Empleado employee in employees)
                    comboEmployee.Items.Add(employee);

                if (comboEmployee.Items.Count > 0)
                    comboEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void PrepararInterfaz()
        {
            numericYear.Minimum = 2000;
            numericYear.Maximum = 2100;
            numericYear.Value = DateTime.Now.Year;

            numericMonth.Minimum = 1;
            numericMonth.Maximum = 12;
            numericMonth.Value = DateTime.Now.Month;

            comboOffice.DropDownStyle = ComboBoxStyle.DropDownList;
            comboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboReportType.DropDownStyle = ComboBoxStyle.DropDownList;

            FormatGrid();
            MostrarFiltros();
        }

        private void comboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarFiltros();
        }

        private void MostrarFiltros()
        {
            string tipo = "";

            if (comboReportType.SelectedItem != null)
                tipo = comboReportType.SelectedItem.ToString();

            bool usaMes = tipo == "Nóminas de un mes" || tipo == "Gasto por oficina en un mes";
            bool usaOficina = tipo == "Nóminas de un mes";
            bool usaEmpleado = tipo == "Nóminas de un empleado";

            lblYear.Visible = usaMes;
            numericYear.Visible = usaMes;

            lblMonth.Visible = usaMes;
            numericMonth.Visible = usaMes;

            lblOffice.Visible = usaOficina;
            comboOffice.Visible = usaOficina;

            lblEmployee.Visible = usaEmpleado;
            comboEmployee.Visible = usaEmpleado;

            lblStatus.Text = "Seleccione los filtros y pulse Mostrar informe.";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboReportType.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un tipo de informe.");
                    return;
                }

                string tipo = comboReportType.SelectedItem.ToString();

                if (tipo == "Nóminas de un mes")
                    MostrarNominasMes();
                else if (tipo == "Nóminas de un empleado")
                    MostrarNominasEmpleado();
                else if (tipo == "Trienios por sede")
                    MostrarTrieniosPorSede();
                else if (tipo == "Gasto por oficina en un mes")
                    MostrarGastoOficina();
                else if (tipo == "Gasto por país y mes")
                    MostrarGastoPaisMes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar informe: " + ex.Message);
            }
        }

        private void MostrarNominasMes()
        {
            int year = Convert.ToInt32(numericYear.Value);
            int month = Convert.ToInt32(numericMonth.Value);

            List<string[]> filas;

            if (comboOffice.SelectedItem is Office office)
                filas = reportdom.NominasPorMesYOficina(year, month, office.IdOffice);
            else
                filas = reportdom.NominasPorMes(year, month);

            string[] columnas = { "Empleado", "Año", "Mes", "Bruto", "Neto", "Bonus (%)" };

            if (comboOffice.SelectedItem is Office)
                columnas = new string[] { "Empleado", "Año", "Mes", "Bruto", "Neto", "Bonus (%)", "Oficina" };

            MostrarTabla(filas, columnas);
        }

        private void MostrarNominasEmpleado()
        {
            if (!(comboEmployee.SelectedItem is Empleado empleado))
            {
                MessageBox.Show("Seleccione un empleado.");
                return;
            }

            List<string[]> filas = reportdom.NominasPorEmpleado(empleado.IdEmployee);
            string[] columnas = { "Empleado", "Año", "Mes", "Bruto", "Neto", "Bonus (%)" };

            MostrarTabla(filas, columnas);
        }

        private void MostrarTrieniosPorSede()
        {
            List<string[]> filas = reportdom.TrieniosPorSede();
            string[] columnas = { "ID oficina", "Ciudad", "Empleado", "Trienios" };

            MostrarTabla(filas, columnas);
        }

        private void MostrarGastoOficina()
        {
            int year = Convert.ToInt32(numericYear.Value);
            int month = Convert.ToInt32(numericMonth.Value);

            List<string[]> filas = reportdom.GastoPorOficina(year, month);
            string[] columnas = { "ID oficina", "Ciudad", "Gasto bruto" };

            MostrarTabla(filas, columnas);
        }

        private void MostrarGastoPaisMes()
        {
            List<string[]> filas = reportdom.GastoPorPaisYMes();
            string[] columnas = { "País", "Año", "Mes", "Gasto bruto" };

            MostrarTabla(filas, columnas);
        }

        private void MostrarTabla(List<string[]> filas, string[] columnas)
        {
            DataTable tabla = new DataTable();

            for (int i = 0; i < columnas.Length; i++)
                tabla.Columns.Add(columnas[i]);

            foreach (string[] fila in filas)
            {
                DataRow row = tabla.NewRow();

                for (int i = 0; i < columnas.Length && i < fila.Length; i++)
                    row[i] = fila[i];

                tabla.Rows.Add(row);
            }

            dataGridView.DataSource = tabla;
            FormatGrid();

            if (filas.Count == 0)
                lblStatus.Text = "No hay datos para mostrar.";
            else
                lblStatus.Text = "Registros encontrados: " + filas.Count;
        }

        private void FormatGrid()
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.RowHeadersVisible = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ReadOnly = true;
        }
    }
}