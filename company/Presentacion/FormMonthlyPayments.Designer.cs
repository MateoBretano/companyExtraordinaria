using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.presentacion
{
    partial class FormMonthlyPayments
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpGeneration;
        private Label lblYear;
        private Label lblMonth;
        private ComboBox cmbYear;
        private ComboBox cmbMonth;
        private Button btnGenerate;
        private Button btnClose;
        private Label lblInfo;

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
            this.grpGeneration = new GroupBox();
            this.lblYear = new Label();
            this.lblMonth = new Label();
            this.cmbYear = new ComboBox();
            this.cmbMonth = new ComboBox();
            this.btnGenerate = new Button();
            this.btnClose = new Button();
            this.lblInfo = new Label();

            this.grpGeneration.SuspendLayout();
            this.SuspendLayout();

            // grpGeneration
            this.grpGeneration.Text = "Generación de Nóminas";
            this.grpGeneration.Location = new Point(20, 20);
            this.grpGeneration.Size = new Size(400, 240);
            this.grpGeneration.Name = "grpGeneration";

            // lblYear
            this.lblYear.Location = new Point(25, 45);
            this.lblYear.Size = new Size(100, 20);
            this.lblYear.Name = "lblYear";
            this.lblYear.Text = "Año:";

            // cmbYear
            this.cmbYear.Location = new Point(150, 42);
            this.cmbYear.Size = new Size(180, 23);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblMonth
            this.lblMonth.Location = new Point(25, 85);
            this.lblMonth.Size = new Size(100, 20);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Text = "Mes:";

            // cmbMonth
            this.cmbMonth.Location = new Point(150, 82);
            this.cmbMonth.Size = new Size(180, 23);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblInfo
            this.lblInfo.Location = new Point(25, 125);
            this.lblInfo.Size = new Size(330, 45);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Text = "Selecciona un año y un mes pasado para generar automáticamente las nóminas mensuales.";
            this.lblInfo.AutoSize = false;

            // btnGenerate
            this.btnGenerate.Location = new Point(70, 185);
            this.btnGenerate.Size = new Size(110, 32);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Text = "Generar";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new EventHandler(this.btnGenerate_Click);

            // btnClose
            this.btnClose.Location = new Point(210, 185);
            this.btnClose.Size = new Size(110, 32);
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Salir";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // Añadir controles al GroupBox
            this.grpGeneration.Controls.Add(this.lblYear);
            this.grpGeneration.Controls.Add(this.cmbYear);
            this.grpGeneration.Controls.Add(this.lblMonth);
            this.grpGeneration.Controls.Add(this.cmbMonth);
            this.grpGeneration.Controls.Add(this.lblInfo);
            this.grpGeneration.Controls.Add(this.btnGenerate);
            this.grpGeneration.Controls.Add(this.btnClose);

            // FormMonthlyPayments
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(445, 280);
            this.Controls.Add(this.grpGeneration);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMonthlyPayments";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Generación de Nóminas";
            this.Load += new EventHandler(this.FormMonthlyPayments_Load);

            this.grpGeneration.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}