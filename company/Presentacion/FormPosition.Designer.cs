using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormPositions
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvPositions;
        private GroupBox grpDetails;
        private TextBox txtPosName;
        private ComboBox cmbEmployee;
        private ComboBox cmbOffice;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private CheckBox chkNoEndDate;
        private NumericUpDown numYearSalary;
        private Label lblPosName;
        private Label lblEmployee;
        private Label lblOffice;
        private Label lblStartDate;
        private Label lblEndDate;
        private Label lblYearSalary;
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvPositions = new DataGridView();
            this.grpDetails = new GroupBox();
            this.txtPosName = new TextBox();
            this.cmbEmployee = new ComboBox();
            this.cmbOffice = new ComboBox();
            this.dtpStartDate = new DateTimePicker();
            this.dtpEndDate = new DateTimePicker();
            this.chkNoEndDate = new CheckBox();
            this.numYearSalary = new NumericUpDown();
            this.lblPosName = new Label();
            this.lblEmployee = new Label();
            this.lblOffice = new Label();
            this.lblStartDate = new Label();
            this.lblEndDate = new Label();
            this.lblYearSalary = new Label();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnQuit = new Button();
            this.btnClear = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).BeginInit();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYearSalary)).BeginInit();
            this.SuspendLayout();

            // dgvPositions
            this.dgvPositions.Location = new Point(20, 20);
            this.dgvPositions.Size = new Size(760, 470);
            this.dgvPositions.Name = "dgvPositions";
            this.dgvPositions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPositions.MultiSelect = false;
            this.dgvPositions.AutoGenerateColumns = false;
            this.dgvPositions.ReadOnly = true;
            this.dgvPositions.AllowUserToAddRows = false;
            this.dgvPositions.AllowUserToDeleteRows = false;
            this.dgvPositions.AllowUserToResizeRows = false;
            this.dgvPositions.SelectionChanged += new EventHandler(this.dgvPositions_SelectionChanged);
            this.dgvPositions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPositions.RowTemplate.Height = 28;
            this.dgvPositions.BackgroundColor = Color.White;
            this.dgvPositions.BorderStyle = BorderStyle.FixedSingle;
            this.dgvPositions.GridColor = Color.LightGray;
            this.dgvPositions.RowHeadersVisible = false;
            this.dgvPositions.EnableHeadersVisualStyles = false;
            this.dgvPositions.ColumnHeadersDefaultCellStyle.BackColor = Color.WhiteSmoke;
            this.dgvPositions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvPositions.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.dgvPositions.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            this.dgvPositions.DefaultCellStyle.SelectionForeColor = Color.Black;

            var colId = new DataGridViewTextBoxColumn();
            colId.Name = "colId";
            colId.DataPropertyName = "IdPosition";
            colId.HeaderText = "ID";
            colId.FillWeight = 12F;

            var colName = new DataGridViewTextBoxColumn();
            colName.Name = "colName";
            colName.DataPropertyName = "PosName";
            colName.HeaderText = "Puesto";
            colName.FillWeight = 22F;

            var colEmployee = new DataGridViewTextBoxColumn();
            colEmployee.Name = "colEmployee";
            colEmployee.DataPropertyName = "PosEmployee";
            colEmployee.HeaderText = "Empleado";
            colEmployee.FillWeight = 14F;

            var colOffice = new DataGridViewTextBoxColumn();
            colOffice.Name = "colOffice";
            colOffice.DataPropertyName = "PosOffice";
            colOffice.HeaderText = "Oficina";
            colOffice.FillWeight = 14F;

            var colStart = new DataGridViewTextBoxColumn();
            colStart.Name = "colStart";
            colStart.DataPropertyName = "PosStartDate";
            colStart.HeaderText = "Fecha inicio";
            colStart.DefaultCellStyle.Format = "d";
            colStart.FillWeight = 18F;

            var colEnd = new DataGridViewTextBoxColumn();
            colEnd.Name = "colEnd";
            colEnd.DataPropertyName = "PosEndDate";
            colEnd.HeaderText = "Fecha fin";
            colEnd.DefaultCellStyle.Format = "d";
            colEnd.FillWeight = 18F;

            var colSalary = new DataGridViewTextBoxColumn();
            colSalary.Name = "colSalary";
            colSalary.DataPropertyName = "PosYearSalary";
            colSalary.HeaderText = "Salario anual";
            colSalary.DefaultCellStyle.Format = "N2";
            colSalary.FillWeight = 18F;

            this.dgvPositions.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colName, colEmployee, colOffice, colStart, colEnd, colSalary
            });

            // grpDetails
            this.grpDetails.Text = "Detalle / Nueva Posición";
            this.grpDetails.Location = new Point(800, 20);
            this.grpDetails.Size = new Size(380, 470);
            this.grpDetails.Name = "grpDetails";

            // lblPosName
            this.lblPosName.Location = new Point(20, 45);
            this.lblPosName.Size = new Size(130, 20);
            this.lblPosName.Name = "lblPosName";
            this.lblPosName.Text = "Puesto:";

            // txtPosName
            this.txtPosName.Location = new Point(165, 42);
            this.txtPosName.Size = new Size(170, 23);
            this.txtPosName.Name = "txtPosName";

            // lblEmployee
            this.lblEmployee.Location = new Point(20, 85);
            this.lblEmployee.Size = new Size(130, 20);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Text = "Empleado:";

            // cmbEmployee
            this.cmbEmployee.Location = new Point(165, 82);
            this.cmbEmployee.Size = new Size(170, 23);
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblOffice
            this.lblOffice.Location = new Point(20, 125);
            this.lblOffice.Size = new Size(130, 20);
            this.lblOffice.Name = "lblOffice";
            this.lblOffice.Text = "Oficina:";

            // cmbOffice
            this.cmbOffice.Location = new Point(165, 122);
            this.cmbOffice.Size = new Size(170, 23);
            this.cmbOffice.Name = "cmbOffice";
            this.cmbOffice.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblStartDate
            this.lblStartDate.Location = new Point(20, 165);
            this.lblStartDate.Size = new Size(130, 20);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Text = "Fecha inicio:";

            // dtpStartDate
            this.dtpStartDate.Location = new Point(165, 162);
            this.dtpStartDate.Size = new Size(170, 23);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Format = DateTimePickerFormat.Short;

            // lblEndDate
            this.lblEndDate.Location = new Point(20, 205);
            this.lblEndDate.Size = new Size(130, 20);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Text = "Fecha fin:";

            // dtpEndDate
            this.dtpEndDate.Location = new Point(165, 202);
            this.dtpEndDate.Size = new Size(170, 23);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Format = DateTimePickerFormat.Short;

            // chkNoEndDate
            this.chkNoEndDate.Location = new Point(165, 232);
            this.chkNoEndDate.Size = new Size(170, 24);
            this.chkNoEndDate.Name = "chkNoEndDate";
            this.chkNoEndDate.Text = "Sin fecha de fin";
            this.chkNoEndDate.Checked = true;
            this.chkNoEndDate.CheckedChanged += new EventHandler(this.chkNoEndDate_CheckedChanged);

            // lblYearSalary
            this.lblYearSalary.Location = new Point(20, 275);
            this.lblYearSalary.Size = new Size(130, 20);
            this.lblYearSalary.Name = "lblYearSalary";
            this.lblYearSalary.Text = "Salario anual:";

            // numYearSalary
            this.numYearSalary.Location = new Point(165, 272);
            this.numYearSalary.Size = new Size(170, 23);
            this.numYearSalary.Name = "numYearSalary";
            this.numYearSalary.DecimalPlaces = 2;
            this.numYearSalary.Minimum = 0;
            this.numYearSalary.Maximum = 1000000;
            this.numYearSalary.Increment = 100;
            this.numYearSalary.TextAlign = HorizontalAlignment.Right;

            // btnAdd
            this.btnAdd.Location = new Point(20, 330);
            this.btnAdd.Size = new Size(85, 32);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Text = "Añadir";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.Location = new Point(115, 330);
            this.btnUpdate.Size = new Size(85, 32);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new Point(210, 330);
            this.btnDelete.Size = new Size(85, 32);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Borrar";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.Location = new Point(70, 385);
            this.btnClear.Size = new Size(85, 32);
            this.btnClear.Name = "btnClear";
            this.btnClear.Text = "Limpiar";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            // btnQuit
            this.btnQuit.Location = new Point(185, 385);
            this.btnQuit.Size = new Size(85, 32);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Text = "Salir";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new EventHandler(this.btnQuit_Click);

            this.grpDetails.Controls.Add(this.lblPosName);
            this.grpDetails.Controls.Add(this.txtPosName);
            this.grpDetails.Controls.Add(this.lblEmployee);
            this.grpDetails.Controls.Add(this.cmbEmployee);
            this.grpDetails.Controls.Add(this.lblOffice);
            this.grpDetails.Controls.Add(this.cmbOffice);
            this.grpDetails.Controls.Add(this.lblStartDate);
            this.grpDetails.Controls.Add(this.dtpStartDate);
            this.grpDetails.Controls.Add(this.lblEndDate);
            this.grpDetails.Controls.Add(this.dtpEndDate);
            this.grpDetails.Controls.Add(this.chkNoEndDate);
            this.grpDetails.Controls.Add(this.lblYearSalary);
            this.grpDetails.Controls.Add(this.numYearSalary);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);
            this.grpDetails.Controls.Add(this.btnQuit);

            // FormPositions
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1210, 515);
            this.Controls.Add(this.dgvPositions);
            this.Controls.Add(this.grpDetails);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPositions";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gestión de Positions";
            this.Load += new EventHandler(this.FormPositions_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYearSalary)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}