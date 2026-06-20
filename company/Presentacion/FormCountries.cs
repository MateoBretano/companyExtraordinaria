using System;
using System.Windows.Forms;
using WinFormsApp1.dominio;
using company.Persistencia;

namespace WinFormsApp1.presentacion
{
    public partial class FormCountries : Form
    {
        private Countrydom countrydom;

        public FormCountries()
        {
            InitializeComponent();
            countrydom = new Countrydom();
        }

        private void FormCountries_Load(object sender, EventArgs e)
        {
            RefrescarLista();
        }

        private void RefrescarLista()
        {
            try
            {
                dgvCountries.SelectionChanged -= dgvCountries_SelectionChanged;

                dgvCountries.DataSource = null;
                dgvCountries.DataSource = countrydom.LeerTodos();

                dgvCountries.ClearSelection();
                LimpiarCampos();
                PrepararModoAlta();

                dgvCountries.SelectionChanged += dgvCountries_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los países: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNameCountry.Clear();
            numTaxBaseCountry.Value = 0;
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
            if (txtNameCountry.Text.Trim() == "")
            {
                MessageBox.Show("Debes introducir el nombre del país.");
                txtNameCountry.Focus();
                return false;
            }

            return true;
        }

        private Country ObtenerPaisSeleccionado()
        {
            if (dgvCountries.SelectedRows.Count == 0)
                return null;

            return dgvCountries.SelectedRows[0].DataBoundItem as Country;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Country c = new Country();
            c.CouName = txtNameCountry.Text.Trim();
            c.CouTaxBase = numTaxBaseCountry.Value;

            try
            {
                countrydom.Insertar(c);
                MessageBox.Show("País insertado correctamente. Código generado: " + c.IdCountry);
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Country c = ObtenerPaisSeleccionado();

            if (c == null)
            {
                MessageBox.Show("Debes seleccionar un país.");
                return;
            }

            if (!ValidarDatos())
                return;

            c.CouName = txtNameCountry.Text.Trim();
            c.CouTaxBase = numTaxBaseCountry.Value;

            try
            {
                countrydom.Actualizar(c);
                MessageBox.Show("País actualizado correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Country c = ObtenerPaisSeleccionado();

            if (c == null)
            {
                MessageBox.Show("Debes seleccionar un país.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar el país " + c.CouName + "?",
                "Confirmar",
                MessageBoxButtons.YesNo
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                countrydom.Eliminar(c);
                MessageBox.Show("País eliminado correctamente.");
                RefrescarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvCountries_SelectionChanged(object sender, EventArgs e)
        {
            Country c = ObtenerPaisSeleccionado();

            if (c == null)
                return;

            txtNameCountry.Text = c.CouName;
            numTaxBaseCountry.Value = c.CouTaxBase;

            PrepararModoEdicion();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvCountries.ClearSelection();
            LimpiarCampos();
            PrepararModoAlta();
            txtNameCountry.Focus();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}