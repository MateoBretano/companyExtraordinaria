using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormCountries
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvCountries;
        private GroupBox grpDetails;
        private TextBox txtNameCountry;
        private NumericUpDown numTaxBaseCountry;
        private Label lblName;
        private Label lblTaxBase;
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
            this.dgvCountries = new DataGridView();
            this.txtNameCountry = new TextBox();
            this.numTaxBaseCountry = new NumericUpDown();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnQuit = new Button();
            this.btnClear = new Button();
            this.grpDetails = new GroupBox();
            this.lblName = new Label();
            this.lblTaxBase = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCountries)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxBaseCountry)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.dgvCountries.Location = new Point(20, 20);
            this.dgvCountries.Size = new Size(430, 380);
            this.dgvCountries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCountries.MultiSelect = false;
            this.dgvCountries.AutoGenerateColumns = false;
            this.dgvCountries.ReadOnly = true;
            this.dgvCountries.AllowUserToAddRows = false;
            this.dgvCountries.AllowUserToDeleteRows = false;
            this.dgvCountries.RowHeadersVisible = false;
            this.dgvCountries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCountries.SelectionChanged += new EventHandler(this.dgvCountries_SelectionChanged);

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "IdCountry";
            colId.HeaderText = "Código";

            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.DataPropertyName = "CouName";
            colName.HeaderText = "Nombre";

            DataGridViewTextBoxColumn colTax = new DataGridViewTextBoxColumn();
            colTax.DataPropertyName = "CouTaxBase";
            colTax.HeaderText = "Impuesto (%)";

            this.dgvCountries.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colTax });

            this.grpDetails.Text = "Datos del país";
            this.grpDetails.Location = new Point(470, 20);
            this.grpDetails.Size = new Size(300, 380);

            this.lblName.Location = new Point(20, 40);
            this.lblName.Size = new Size(100, 23);
            this.lblName.Text = "Nombre:";

            this.txtNameCountry.Location = new Point(130, 40);
            this.txtNameCountry.Size = new Size(140, 23);

            this.lblTaxBase.Location = new Point(20, 85);
            this.lblTaxBase.Size = new Size(100, 23);
            this.lblTaxBase.Text = "Impuesto (%):";

            this.numTaxBaseCountry.Location = new Point(130, 85);
            this.numTaxBaseCountry.Size = new Size(140, 23);
            this.numTaxBaseCountry.DecimalPlaces = 2;
            this.numTaxBaseCountry.Minimum = 0;
            this.numTaxBaseCountry.Maximum = 100;

            this.btnAdd.Location = new Point(20, 150);
            this.btnAdd.Size = new Size(80, 30);
            this.btnAdd.Text = "Añadir";
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new Point(110, 150);
            this.btnUpdate.Size = new Size(80, 30);
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(200, 150);
            this.btnDelete.Size = new Size(80, 30);
            this.btnDelete.Text = "Borrar";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new Point(65, 205);
            this.btnClear.Size = new Size(80, 30);
            this.btnClear.Text = "Limpiar";
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.btnQuit.Location = new Point(155, 205);
            this.btnQuit.Size = new Size(80, 30);
            this.btnQuit.Text = "Salir";
            this.btnQuit.Click += new EventHandler(this.btnQuit_Click);

            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtNameCountry);
            this.grpDetails.Controls.Add(this.lblTaxBase);
            this.grpDetails.Controls.Add(this.numTaxBaseCountry);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);
            this.grpDetails.Controls.Add(this.btnQuit);

            this.ClientSize = new Size(800, 430);
            this.Controls.Add(this.dgvCountries);
            this.Controls.Add(this.grpDetails);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormCountries";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de países";
            this.Load += new EventHandler(this.FormCountries_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCountries)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxBaseCountry)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}