using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvEmployees;
        private GroupBox grpDetails;
        private TextBox txtIdEmployee;
        private TextBox txtNameEmployee;
        private ComboBox cmbCountryEmployee;
        private TextBox txtIBANEmployee;
        private Label lblId;
        private Label lblName;
        private Label lblCountry;
        private Label lblIBAN;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnQuit;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvEmployees = new DataGridView();
            this.txtIdEmployee = new TextBox();
            this.txtNameEmployee = new TextBox();
            this.cmbCountryEmployee = new ComboBox();
            this.txtIBANEmployee = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnQuit = new Button();
            this.btnClear = new Button();
            this.grpDetails = new GroupBox();
            this.lblId = new Label();
            this.lblName = new Label();
            this.lblCountry = new Label();
            this.lblIBAN = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.dgvEmployees.Location = new Point(20, 20);
            this.dgvEmployees.Size = new Size(540, 380);
            this.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.AutoGenerateColumns = false;
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            this.dgvEmployees.RowHeadersVisible = false;
            this.dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.SelectionChanged += new EventHandler(this.dgvEmployees_SelectionChanged);

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "IdEmployee";
            colId.HeaderText = "ID";

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.DataPropertyName = "EmpName";
            colName.HeaderText = "Nombre";

            DataGridViewTextBoxColumn colCountry = new DataGridViewTextBoxColumn();
            colCountry.DataPropertyName = "Country";
            colCountry.HeaderText = "País";

            DataGridViewTextBoxColumn colIBAN = new DataGridViewTextBoxColumn();
            colIBAN.DataPropertyName = "EmpIBAN";
            colIBAN.HeaderText = "IBAN";

            this.dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colCountry, colIBAN });

            this.grpDetails.Text = "Datos del empleado";
            this.grpDetails.Location = new Point(580, 20);
            this.grpDetails.Size = new Size(320, 380);

            this.lblId.Location = new Point(20, 35);
            this.lblId.Size = new Size(100, 23);
            this.lblId.Text = "ID:";

            this.txtIdEmployee.Location = new Point(130, 35);
            this.txtIdEmployee.Size = new Size(150, 23);

            this.lblName.Location = new Point(20, 75);
            this.lblName.Size = new Size(100, 23);
            this.lblName.Text = "Nombre:";

            this.txtNameEmployee.Location = new Point(130, 75);
            this.txtNameEmployee.Size = new Size(150, 23);

            this.lblCountry.Location = new Point(20, 115);
            this.lblCountry.Size = new Size(100, 23);
            this.lblCountry.Text = "País:";

            this.cmbCountryEmployee.Location = new Point(130, 115);
            this.cmbCountryEmployee.Size = new Size(150, 23);
            this.cmbCountryEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblIBAN.Location = new Point(20, 155);
            this.lblIBAN.Size = new Size(100, 23);
            this.lblIBAN.Text = "IBAN:";

            this.txtIBANEmployee.Location = new Point(130, 155);
            this.txtIBANEmployee.Size = new Size(150, 23);

            this.btnAdd.Location = new Point(20, 215);
            this.btnAdd.Size = new Size(80, 30);
            this.btnAdd.Text = "Añadir";
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new Point(115, 215);
            this.btnUpdate.Size = new Size(80, 30);
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(210, 215);
            this.btnDelete.Size = new Size(80, 30);
            this.btnDelete.Text = "Borrar";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new Point(70, 270);
            this.btnClear.Size = new Size(80, 30);
            this.btnClear.Text = "Limpiar";
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.btnQuit.Location = new Point(170, 270);
            this.btnQuit.Size = new Size(80, 30);
            this.btnQuit.Text = "Salir";
            this.btnQuit.Click += new EventHandler(this.btnQuit_Click);

            this.grpDetails.Controls.Add(this.lblId);
            this.grpDetails.Controls.Add(this.txtIdEmployee);
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtNameEmployee);
            this.grpDetails.Controls.Add(this.lblCountry);
            this.grpDetails.Controls.Add(this.cmbCountryEmployee);
            this.grpDetails.Controls.Add(this.lblIBAN);
            this.grpDetails.Controls.Add(this.txtIBANEmployee);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);
            this.grpDetails.Controls.Add(this.btnQuit);

            this.ClientSize = new Size(930, 430);
            this.Controls.Add(this.dgvEmployees);
            this.Controls.Add(this.grpDetails);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormEmpleados";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de empleados";
            this.Load += new EventHandler(this.FormEmpleados_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}