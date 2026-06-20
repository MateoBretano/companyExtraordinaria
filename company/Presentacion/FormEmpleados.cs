using System;
using System.Windows.Forms;
using WinFormsApp1.dominio;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormEmpleados : Form
    {
        private Empleadodom empleadodom;
        private Countrydom countrydom;

        public FormEmpleados()
        {
            InitializeComponent();
            empleadodom = new Empleadodom();
            countrydom = new Countrydom();
        }

        private void FormEmpleados_Load(object sender, EventArgs e)
        {
            CargarPaises();
            RefrescarLista();
        }

        private void CargarPaises()
        {
            try
            {
                cmbCountryEmployee.DataSource = null;
                cmbCountryEmployee.DataSource = countrydom.LeerTodos();
                cmbCountryEmployee.DisplayMember = "CouName";
                cmbCountryEmployee.ValueMember = "IdCountry";
                cmbCountryEmployee.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar países: " + ex.Message);
            }
        }

        private void RefrescarLista()
        {
            try
            {
                dgvEmployees.SelectionChanged -= dgvEmployees_SelectionChanged;

                dgvEmployees.DataSource = null;
                dgvEmployees.DataSource = empleadodom.LeerTodos();

                dgvEmployees.ClearSelection();
                LimpiarCampos();
                PrepararModoAlta();

                dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtIdEmployee.Clear();
            txtNameEmployee.Clear();
            txtIBANEmployee.Clear();
            cmbCountryEmployee.SelectedIndex = -1;
        }

        private void PrepararModoAlta()
        {
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtIdEmployee.Enabled = true;
        }

        private void PrepararModoEdicion()
        {
            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
            txtIdEmployee.Enabled = false;
        }

        private bool ValidarDatos()
        {
            if (txtIdEmployee.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir el ID del empleado.");
                txtIdEmployee.Focus();
                return false;
            }

            int idEmpleado;

            if (!int.TryParse(txtIdEmployee.Text.Trim(), out idEmpleado) || idEmpleado <= 0)
            {
                MessageBox.Show("El ID debe ser un número mayor que cero.");
                txtIdEmployee.Focus();
                return false;
            }

            if (txtNameEmployee.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir el nombre del empleado.");
                txtNameEmployee.Focus();
                return false;
            }

            if (cmbCountryEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Debes seleccionar un país.");
                cmbCountryEmployee.Focus();
                return false;
            }

            if (txtIBANEmployee.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir el IBAN.");
                txtIBANEmployee.Focus();
                return false;
            }

            return true;
        }

        private Empleado ObtenerEmpleadoSeleccionado()
        {
            if (dgvEmployees.SelectedRows.Count == 0)
                return null;

            return dgvEmployees.SelectedRows[0].DataBoundItem as Empleado;
        }

        private Empleado CrearEmpleadoDesdeCampos()
        {
            Empleado empleado = new Empleado();

            empleado.IdEmployee = Convert.ToInt32(txtIdEmployee.Text.Trim());
            empleado.EmpName = txtNameEmployee.Text.Trim();
            empleado.EmpIBAN = txtIBANEmployee.Text.Trim();
            empleado.Country = cmbCountryEmployee.SelectedItem as Country;

            return empleado;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Empleado empleado = CrearEmpleadoDesdeCampos();

            try
            {
                empleadodom.InsertarEmpleado(empleado);
                MessageBox.Show("Empleado insertado correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Empleado empleado = ObtenerEmpleadoSeleccionado();

            if (empleado == null)
            {
                MessageBox.Show("Debes seleccionar un empleado.");
                return;
            }

            if (!ValidarDatos())
                return;

            empleado.EmpName = txtNameEmployee.Text.Trim();
            empleado.EmpIBAN = txtIBANEmployee.Text.Trim();
            empleado.Country = cmbCountryEmployee.SelectedItem as Country;

            try
            {
                empleadodom.ActualizarEmpleado(empleado);
                MessageBox.Show("Empleado actualizado correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Empleado empleado = ObtenerEmpleadoSeleccionado();

            if (empleado == null)
            {
                MessageBox.Show("Debes seleccionar un empleado.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar el empleado " + empleado.EmpName + "?",
                "Confirmar",
                MessageBoxButtons.YesNo
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                empleadodom.EliminarEmpleado(empleado);
                MessageBox.Show("Empleado eliminado correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            Empleado empleado = ObtenerEmpleadoSeleccionado();

            if (empleado == null)
                return;

            txtIdEmployee.Text = empleado.IdEmployee.ToString();
            txtNameEmployee.Text = empleado.EmpName;
            txtIBANEmployee.Text = empleado.EmpIBAN;

            if (empleado.Country != null)
                cmbCountryEmployee.SelectedValue = empleado.Country.IdCountry;
            else
                cmbCountryEmployee.SelectedIndex = -1;

            PrepararModoEdicion();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvEmployees.ClearSelection();
            LimpiarCampos();
            PrepararModoAlta();
            txtIdEmployee.Focus();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}