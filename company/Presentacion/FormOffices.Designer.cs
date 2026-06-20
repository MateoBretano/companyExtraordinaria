using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormOffices
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvOffices;
        private GroupBox grpDetails;
        private TextBox txtAddressOffice;
        private TextBox txtCityOffice;
        private ComboBox cmbCountryOffice;
        private NumericUpDown numThreeYearBonusOffice;
        private Label lblAddress;
        private Label lblCity;
        private Label lblCountry;
        private Label lblBonus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnQuit;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvOffices = new DataGridView();
            this.txtAddressOffice = new TextBox();
            this.txtCityOffice = new TextBox();
            this.cmbCountryOffice = new ComboBox();
            this.numThreeYearBonusOffice = new NumericUpDown();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnQuit = new Button();
            this.btnClear = new Button();
            this.grpDetails = new GroupBox();
            this.lblAddress = new Label();
            this.lblCity = new Label();
            this.lblCountry = new Label();
            this.lblBonus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvOffices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreeYearBonusOffice)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.dgvOffices.Location = new Point(20, 20);
            this.dgvOffices.Size = new Size(620, 430);
            this.dgvOffices.Name = "dgvOffices";
            this.dgvOffices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffices.MultiSelect = false;
            this.dgvOffices.AutoGenerateColumns = false;
            this.dgvOffices.ReadOnly = true;
            this.dgvOffices.AllowUserToAddRows = false;
            this.dgvOffices.AllowUserToDeleteRows = false;
            this.dgvOffices.AllowUserToResizeRows = false;
            this.dgvOffices.SelectionChanged += new EventHandler(this.dgvOffices_SelectionChanged);
            this.dgvOffices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffices.RowTemplate.Height = 28;
            this.dgvOffices.BackgroundColor = Color.White;
            this.dgvOffices.BorderStyle = BorderStyle.FixedSingle;
            this.dgvOffices.GridColor = Color.LightGray;
            this.dgvOffices.RowHeadersVisible = false;
            this.dgvOffices.EnableHeadersVisualStyles = false;
            this.dgvOffices.ColumnHeadersDefaultCellStyle.BackColor = Color.WhiteSmoke;
            this.dgvOffices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvOffices.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.dgvOffices.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            this.dgvOffices.DefaultCellStyle.SelectionForeColor = Color.Black;

            var colId = new DataGridViewTextBoxColumn();
            colId.Name = "colId";
            colId.DataPropertyName = "IdOffice";
            colId.HeaderText = "ID";
            colId.FillWeight = 15F;

            var colAddress = new DataGridViewTextBoxColumn();
            colAddress.Name = "colAddress";
            colAddress.DataPropertyName = "OffAddress";
            colAddress.HeaderText = "Dirección";
            colAddress.FillWeight = 35F;

            var colCity = new DataGridViewTextBoxColumn();
            colCity.Name = "colCity";
            colCity.DataPropertyName = "OffCity";
            colCity.HeaderText = "Ciudad";
            colCity.FillWeight = 25F;

            var colCountry = new DataGridViewTextBoxColumn();
            colCountry.Name = "colCountry";
            colCountry.DataPropertyName = "Country";
            colCountry.HeaderText = "País";
            colCountry.FillWeight = 15F;

            var colBonus = new DataGridViewTextBoxColumn();
            colBonus.Name = "colBonus";
            colBonus.DataPropertyName = "OffThreeYearBonus";
            colBonus.HeaderText = "Bonus (%)";
            colBonus.DefaultCellStyle.Format = "N2";
            colBonus.FillWeight = 20F;

            this.dgvOffices.Columns.AddRange(
                new DataGridViewColumn[] { colId, colAddress, colCity, colCountry, colBonus });

            this.grpDetails.Text = "Detalle / Nueva Oficina";
            this.grpDetails.Location = new Point(660, 20);
            this.grpDetails.Size = new Size(340, 430);
            this.grpDetails.Name = "grpDetails";

            this.lblAddress.Location = new Point(20, 50);
            this.lblAddress.Size = new Size(120, 20);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Dirección:";

            this.txtAddressOffice.Location = new Point(155, 47);
            this.txtAddressOffice.Size = new Size(150, 23);
            this.txtAddressOffice.Name = "txtAddressOffice";

            this.lblCity.Location = new Point(20, 95);
            this.lblCity.Size = new Size(120, 20);
            this.lblCity.Name = "lblCity";
            this.lblCity.Text = "Ciudad:";

            this.txtCityOffice.Location = new Point(155, 92);
            this.txtCityOffice.Size = new Size(150, 23);
            this.txtCityOffice.Name = "txtCityOffice";

            this.lblCountry.Location = new Point(20, 140);
            this.lblCountry.Size = new Size(120, 20);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Text = "País:";

            this.cmbCountryOffice.Location = new Point(155, 137);
            this.cmbCountryOffice.Size = new Size(150, 23);
            this.cmbCountryOffice.Name = "cmbCountryOffice";
            this.cmbCountryOffice.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblBonus.Location = new Point(20, 185);
            this.lblBonus.Size = new Size(120, 20);
            this.lblBonus.Name = "lblBonus";
            this.lblBonus.Text = "Bonus trienio (%):";

            this.numThreeYearBonusOffice.Location = new Point(155, 182);
            this.numThreeYearBonusOffice.Size = new Size(150, 23);
            this.numThreeYearBonusOffice.Name = "numThreeYearBonusOffice";
            this.numThreeYearBonusOffice.DecimalPlaces = 2;
            this.numThreeYearBonusOffice.Minimum = 0;
            this.numThreeYearBonusOffice.Maximum = 100;
            this.numThreeYearBonusOffice.Increment = 0.01M;
            this.numThreeYearBonusOffice.TextAlign = HorizontalAlignment.Right;

            this.btnAdd.Location = new Point(20, 245);
            this.btnAdd.Size = new Size(80, 32);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Añadir";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new Point(115, 245);
            this.btnUpdate.Size = new Size(80, 32);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new Point(210, 245);
            this.btnDelete.Size = new Size(80, 32);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Borrar";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new Point(70, 300);
            this.btnClear.Size = new Size(80, 32);
            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "Limpiar";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.btnQuit.Location = new Point(170, 300);
            this.btnQuit.Size = new Size(80, 32);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Text = "Salir";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new EventHandler(this.btnQuit_Click);

            this.grpDetails.Controls.Add(this.lblAddress);
            this.grpDetails.Controls.Add(this.txtAddressOffice);
            this.grpDetails.Controls.Add(this.lblCity);
            this.grpDetails.Controls.Add(this.txtCityOffice);
            this.grpDetails.Controls.Add(this.lblCountry);
            this.grpDetails.Controls.Add(this.cmbCountryOffice);
            this.grpDetails.Controls.Add(this.lblBonus);
            this.grpDetails.Controls.Add(this.numThreeYearBonusOffice);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);
            this.grpDetails.Controls.Add(this.btnQuit);

            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1030, 470);
            this.Controls.Add(this.dgvOffices);
            this.Controls.Add(this.grpDetails);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormOffices";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de Offices";
            this.Load += new EventHandler(this.FormOffices_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvOffices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThreeYearBonusOffice)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}