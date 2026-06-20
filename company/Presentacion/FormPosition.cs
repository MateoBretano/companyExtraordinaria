using System;
using System.Windows.Forms;
using WinFormsApp1.dominio;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormPositions : Form
    {
        private Positiondom positiondom;
        private Empleadodom empleadodom;
        private Officedom officedom;

        public FormPositions()
        {
            InitializeComponent();
            positiondom = new Positiondom();
            empleadodom = new Empleadodom();
            officedom = new Officedom();
        }

        private void FormPositions_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
            CargarOficinas();
            RefrescarLista();
            PrepararModoAlta();
        }

        private void CargarEmpleados()
        {
            try
            {
                cmbEmployee.DataSource = null;
                cmbEmployee.DataSource = empleadodom.LeerTodos();
                cmbEmployee.DisplayMember = "EmpName";
                cmbEmployee.ValueMember = "IdEmployee";
                cmbEmployee.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void CargarOficinas()
        {
            try
            {
                cmbOffice.DataSource = null;
                cmbOffice.DataSource = officedom.LeerTodos();
                cmbOffice.DisplayMember = "OffAddress";
                cmbOffice.ValueMember = "IdOffice";
                cmbOffice.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar oficinas: " + ex.Message);
            }
        }

        private void RefrescarLista()
        {
            try
            {
                dgvPositions.SelectionChanged -= dgvPositions_SelectionChanged;

                dgvPositions.DataSource = null;
                dgvPositions.DataSource = positiondom.LeerTodos();

                dgvPositions.ClearSelection();
                LimpiarCampos();
                PrepararModoAlta();

                dgvPositions.SelectionChanged += dgvPositions_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar posiciones: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtPosName.Clear();
            cmbEmployee.SelectedIndex = -1;
            cmbOffice.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
            chkNoEndDate.Checked = true;
            dtpEndDate.Enabled = false;
            numYearSalary.Value = 0;
        }

        private void PrepararModoAlta()
        {
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void PrepararModoEdicion()
        {
            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private bool ValidarDatos()
        {
            if (txtPosName.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir el puesto.");
                txtPosName.Focus();
                return false;
            }

            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Debes seleccionar un empleado.");
                cmbEmployee.Focus();
                return false;
            }

            if (cmbOffice.SelectedIndex == -1)
            {
                MessageBox.Show("Debes seleccionar una oficina.");
                cmbOffice.Focus();
                return false;
            }

            if (!chkNoEndDate.Checked)
            {
                if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
                {
                    MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio.");
                    dtpEndDate.Focus();
                    return false;
                }

                if (dtpEndDate.Value.Date >= DateTime.Today)
                {
                    MessageBox.Show("Si la fecha de fin tiene valor, debe ser una fecha pasada.");
                    dtpEndDate.Focus();
                    return false;
                }
            }

            if (numYearSalary.Value <= 0)
            {
                MessageBox.Show("El salario anual debe ser mayor que cero.");
                numYearSalary.Focus();
                return false;
            }

            return true;
        }

        private Position ObtenerPositionSeleccionada()
        {
            if (dgvPositions.SelectedRows.Count == 0)
                return null;

            return dgvPositions.SelectedRows[0].DataBoundItem as Position;
        }

        private Position CrearPositionDesdeCampos()
        {
            Position position = new Position();

            position.PosName = txtPosName.Text.Trim();
            position.Employee = cmbEmployee.SelectedItem as Empleado;
            position.Office = cmbOffice.SelectedItem as Office;
            position.PosStartDate = dtpStartDate.Value.Date;

            if (chkNoEndDate.Checked)
                position.PosEndDate = null;
            else
                position.PosEndDate = dtpEndDate.Value.Date;

            position.PosYearSalary = numYearSalary.Value;

            return position;
        }

        private void chkNoEndDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpEndDate.Enabled = !chkNoEndDate.Checked;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Position position = CrearPositionDesdeCampos();

            try
            {
                positiondom.InsertarPosition(position);
                MessageBox.Show("Posición insertada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Position position = ObtenerPositionSeleccionada();

            if (position == null)
            {
                MessageBox.Show("Debes seleccionar una posición.");
                return;
            }

            if (!ValidarDatos())
                return;

            position.PosName = txtPosName.Text.Trim();
            position.Employee = cmbEmployee.SelectedItem as Empleado;
            position.Office = cmbOffice.SelectedItem as Office;
            position.PosStartDate = dtpStartDate.Value.Date;

            if (chkNoEndDate.Checked)
                position.PosEndDate = null;
            else
                position.PosEndDate = dtpEndDate.Value.Date;

            position.PosYearSalary = numYearSalary.Value;

            try
            {
                positiondom.ActualizarPosition(position);
                MessageBox.Show("Posición actualizada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Position position = ObtenerPositionSeleccionada();

            if (position == null)
            {
                MessageBox.Show("Debes seleccionar una posición.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar la posición " + position.PosName + "?",
                "Confirmar",
                MessageBoxButtons.YesNo
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                positiondom.EliminarPosition(position);
                MessageBox.Show("Posición eliminada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvPositions_SelectionChanged(object sender, EventArgs e)
        {
            Position position = ObtenerPositionSeleccionada();

            if (position == null)
                return;

            txtPosName.Text = position.PosName;

            if (position.Employee != null)
                cmbEmployee.SelectedValue = position.Employee.IdEmployee;
            else
                cmbEmployee.SelectedIndex = -1;

            if (position.Office != null)
                cmbOffice.SelectedValue = position.Office.IdOffice;
            else
                cmbOffice.SelectedIndex = -1;

            dtpStartDate.Value = position.PosStartDate;

            if (position.PosEndDate.HasValue)
            {
                chkNoEndDate.Checked = false;
                dtpEndDate.Enabled = true;
                dtpEndDate.Value = position.PosEndDate.Value;
            }
            else
            {
                chkNoEndDate.Checked = true;
                dtpEndDate.Enabled = false;
                dtpEndDate.Value = DateTime.Today;
            }

            numYearSalary.Value = position.PosYearSalary;

            PrepararModoEdicion();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvPositions.ClearSelection();
            LimpiarCampos();
            PrepararModoAlta();
            txtPosName.Focus();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}