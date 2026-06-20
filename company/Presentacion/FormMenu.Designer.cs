using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormMenu
    {
        /// <summary>
        /// Variable requerida del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Button btnCountries;
        private Button btnEmployees;
        private Button btnOffices;
        private Button btnPositions;
        private Button btnMonthlyPayments;
        private Button btnExit;
        private Label lblTitle;

        /// <summary>
        /// Liberar recursos utilizados.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnCountries = new Button();
            this.btnEmployees = new Button();
            this.btnOffices = new Button();
            this.btnPositions = new Button();
            this.btnMonthlyPayments = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(70, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(270, 30);
            this.lblTitle.Text = "Gestión de la Empresa";

            // btnCountries
            this.btnCountries.Location = new Point(110, 85);
            this.btnCountries.Name = "btnCountries";
            this.btnCountries.Size = new Size(190, 40);
            this.btnCountries.Text = "Gestionar Countries";
            this.btnCountries.UseVisualStyleBackColor = true;
            this.btnCountries.Click += new EventHandler(this.btnCountries_Click);

            // btnEmployees
            this.btnEmployees.Location = new Point(110, 135);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new Size(190, 40);
            this.btnEmployees.Text = "Gestionar Employees";
            this.btnEmployees.UseVisualStyleBackColor = true;
            this.btnEmployees.Click += new EventHandler(this.btnEmployees_Click);

            // btnOffices
            this.btnOffices.Location = new Point(110, 185);
            this.btnOffices.Name = "btnOffices";
            this.btnOffices.Size = new Size(190, 40);
            this.btnOffices.Text = "Gestionar Offices";
            this.btnOffices.UseVisualStyleBackColor = true;
            this.btnOffices.Click += new EventHandler(this.btnOffices_Click);

            // btnPositions
            this.btnPositions.Location = new Point(110, 235);
            this.btnPositions.Name = "btnPositions";
            this.btnPositions.Size = new Size(190, 40);
            this.btnPositions.Text = "Gestionar Positions";
            this.btnPositions.UseVisualStyleBackColor = true;
            this.btnPositions.Click += new EventHandler(this.btnPositions_Click);

            // btnMonthlyPayments
            this.btnMonthlyPayments.Location = new Point(110, 285);
            this.btnMonthlyPayments.Name = "btnMonthlyPayments";
            this.btnMonthlyPayments.Size = new Size(190, 40);
            this.btnMonthlyPayments.Text = "Generar Nóminas";
            this.btnMonthlyPayments.UseVisualStyleBackColor = true;
            this.btnMonthlyPayments.Click += new EventHandler(this.btnMonthlyPayments_Click);

            // btnReports
            // new button for reports
            Button btnReports = new Button();
            btnReports.Location = new Point(110, 335);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(190, 40);
            btnReports.Text = "Informes";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += new EventHandler(this.btnReports_Click);

            // btnExit
            this.btnExit.Location = new Point(110, 385);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new Size(190, 40);
            this.btnExit.Text = "Salir";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new EventHandler(this.btnExit_Click);

            // FormMenu
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(410, 480);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCountries);
            this.Controls.Add(this.btnEmployees);
            this.Controls.Add(this.btnOffices);
            this.Controls.Add(this.btnPositions);
            this.Controls.Add(this.btnMonthlyPayments);
            this.Controls.Add(btnReports);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMenu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menú Principal";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}