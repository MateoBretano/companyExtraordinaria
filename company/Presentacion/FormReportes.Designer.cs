using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormReportes
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblReportType;
        private ComboBox comboReportType;
        private Label lblYear;
        private NumericUpDown numericYear;
        private Label lblMonth;
        private NumericUpDown numericMonth;
        private Label lblOffice;
        private ComboBox comboOffice;
        private Label lblEmployee;
        private ComboBox comboEmployee;
        private Button btnGenerate;
        private DataGridView dataGridView;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblReportType = new Label();
            this.comboReportType = new ComboBox();
            this.lblYear = new Label();
            this.numericYear = new NumericUpDown();
            this.lblMonth = new Label();
            this.numericMonth = new NumericUpDown();
            this.lblOffice = new Label();
            this.comboOffice = new ComboBox();
            this.lblEmployee = new Label();
            this.comboEmployee = new ComboBox();
            this.btnGenerate = new Button();
            this.dataGridView = new DataGridView();
            this.lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.numericYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();

            this.lblReportType.Location = new Point(20, 20);
            this.lblReportType.Size = new Size(120, 23);
            this.lblReportType.Text = "Tipo de informe:";

            this.comboReportType.Location = new Point(140, 20);
            this.comboReportType.Size = new Size(230, 23);
            this.comboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboReportType.SelectedIndexChanged += new EventHandler(this.comboReportType_SelectedIndexChanged);

            this.lblYear.Location = new Point(400, 20);
            this.lblYear.Size = new Size(40, 23);
            this.lblYear.Text = "Año:";

            this.numericYear.Location = new Point(440, 20);
            this.numericYear.Size = new Size(80, 23);
            this.numericYear.Minimum = 2000;
            this.numericYear.Maximum = 2100;

            this.lblMonth.Location = new Point(540, 20);
            this.lblMonth.Size = new Size(40, 23);
            this.lblMonth.Text = "Mes:";

            this.numericMonth.Location = new Point(580, 20);
            this.numericMonth.Size = new Size(60, 23);
            this.numericMonth.Minimum = 1;
            this.numericMonth.Maximum = 12;

            this.lblOffice.Location = new Point(20, 60);
            this.lblOffice.Size = new Size(120, 23);
            this.lblOffice.Text = "Oficina:";

            this.comboOffice.Location = new Point(140, 60);
            this.comboOffice.Size = new Size(230, 23);
            this.comboOffice.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblEmployee.Location = new Point(400, 60);
            this.lblEmployee.Size = new Size(80, 23);
            this.lblEmployee.Text = "Empleado:";

            this.comboEmployee.Location = new Point(480, 60);
            this.comboEmployee.Size = new Size(220, 23);
            this.comboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnGenerate.Location = new Point(720, 35);
            this.btnGenerate.Size = new Size(130, 35);
            this.btnGenerate.Text = "Mostrar informe";
            this.btnGenerate.Click += new EventHandler(this.btnGenerate_Click);

            this.dataGridView.Location = new Point(20, 110);
            this.dataGridView.Size = new Size(830, 360);
            this.dataGridView.ReadOnly = true;
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.MultiSelect = false;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.lblStatus.Location = new Point(20, 485);
            this.lblStatus.Size = new Size(500, 23);
            this.lblStatus.Text = "Seleccione los filtros y pulse Mostrar informe.";

            this.ClientSize = new Size(880, 520);
            this.Controls.Add(this.lblReportType);
            this.Controls.Add(this.comboReportType);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.numericYear);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.numericMonth);
            this.Controls.Add(this.lblOffice);
            this.Controls.Add(this.comboOffice);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.comboEmployee);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.lblStatus);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormReportes";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Informes";

            ((System.ComponentModel.ISupportInitialize)(this.numericYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
        }
    }
}