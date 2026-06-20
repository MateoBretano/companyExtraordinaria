using System;
using System.Windows.Forms;
using WinFormsApp1.dominio;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormOffices : Form
    {
        private Officedom officedom;
        private Countrydom countrydom;

        public FormOffices()
        {
            InitializeComponent();
            officedom = new Officedom();
            countrydom = new Countrydom();
        }

        private void FormOffices_Load(object sender, EventArgs e)
        {
            CargarPaises();
            RefrescarLista();
        }

        private void CargarPaises()
        {
            try
            {
                cmbCountryOffice.DataSource = null;
                cmbCountryOffice.DataSource = countrydom.LeerTodos();
                cmbCountryOffice.DisplayMember = "CouName";
                cmbCountryOffice.ValueMember = "IdCountry";
                cmbCountryOffice.SelectedIndex = -1;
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
                dgvOffices.SelectionChanged -= dgvOffices_SelectionChanged;

                dgvOffices.DataSource = null;
                dgvOffices.DataSource = officedom.LeerTodos();

                dgvOffices.ClearSelection();
                LimpiarCampos();
                PrepararModoAlta();

                dgvOffices.SelectionChanged += dgvOffices_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar oficinas: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtAddressOffice.Clear();
            txtCityOffice.Clear();
            cmbCountryOffice.SelectedIndex = -1;
            numThreeYearBonusOffice.Value = 0;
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
            if (txtAddressOffice.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir la dirección de la oficina.");
                txtAddressOffice.Focus();
                return false;
            }

            if (txtCityOffice.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir la ciudad de la oficina.");
                txtCityOffice.Focus();
                return false;
            }

            if (cmbCountryOffice.SelectedIndex == -1)
            {
                MessageBox.Show("Debes seleccionar un país.");
                cmbCountryOffice.Focus();
                return false;
            }

            return true;
        }

        private Office ObtenerOfficeSeleccionada()
        {
            if (dgvOffices.SelectedRows.Count == 0)
                return null;

            return dgvOffices.SelectedRows[0].DataBoundItem as Office;
        }

        private Office CrearOfficeDesdeCampos()
        {
            Office office = new Office();

            office.OffAddress = txtAddressOffice.Text.Trim();
            office.OffCity = txtCityOffice.Text.Trim();
            office.Country = cmbCountryOffice.SelectedItem as Country;
            office.OffThreeYearBonus = numThreeYearBonusOffice.Value;

            return office;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Office office = CrearOfficeDesdeCampos();

            try
            {
                officedom.InsertarOffice(office);
                MessageBox.Show("Oficina insertada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Office office = ObtenerOfficeSeleccionada();

            if (office == null)
            {
                MessageBox.Show("Debes seleccionar una oficina.");
                return;
            }

            if (!ValidarDatos())
                return;

            office.OffAddress = txtAddressOffice.Text.Trim();
            office.OffCity = txtCityOffice.Text.Trim();
            office.Country = cmbCountryOffice.SelectedItem as Country;
            office.OffThreeYearBonus = numThreeYearBonusOffice.Value;

            try
            {
                officedom.ActualizarOffice(office);
                MessageBox.Show("Oficina actualizada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Office office = ObtenerOfficeSeleccionada();

            if (office == null)
            {
                MessageBox.Show("Debes seleccionar una oficina.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar la oficina " + office.OffAddress + "?",
                "Confirmar",
                MessageBoxButtons.YesNo
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                officedom.EliminarOffice(office);
                MessageBox.Show("Oficina eliminada correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvOffices_SelectionChanged(object sender, EventArgs e)
        {
            Office office = ObtenerOfficeSeleccionada();

            if (office == null)
                return;

            txtAddressOffice.Text = office.OffAddress;
            txtCityOffice.Text = office.OffCity;
            numThreeYearBonusOffice.Value = office.OffThreeYearBonus;

            if (office.Country != null)
                cmbCountryOffice.SelectedValue = office.Country.IdCountry;
            else
                cmbCountryOffice.SelectedIndex = -1;

            PrepararModoEdicion();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvOffices.ClearSelection();
            LimpiarCampos();
            PrepararModoAlta();
            txtAddressOffice.Focus();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}