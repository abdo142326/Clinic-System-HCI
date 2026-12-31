namespace Clinic_System_HCI
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMonth = new Label();
            cmbMonth = new ComboBox();
            lblYear = new Label();
            nudYear = new NumericUpDown();
            btnShow = new Button();
            lblTotal = new Label();
            lblDoctors = new Label();
            lstDoctors = new ListBox();
            SuspendLayout();
            lblMonth.Location = new Point(20, 23);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(60, 24);
            lblMonth.TabIndex = 0;
            lblMonth.Text = "Month";
            cmbMonth.Location = new Point(90, 20);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(80, 28);
            cmbMonth.TabIndex = 1;
            lblYear.Location = new Point(200, 23);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(50, 24);
            lblYear.TabIndex = 2;
            lblYear.Text = "Year";
            nudYear.Location = new Point(260, 20);
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(100, 27);
            nudYear.TabIndex = 3;
            btnShow.Location = new Point(390, 16);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(100, 36);
            btnShow.TabIndex = 4;
            btnShow.Text = "Show";
            lblTotal.Location = new Point(20, 75);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(400, 24);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total revenue:";
            lblDoctors.Location = new Point(20, 115);
            lblDoctors.Name = "lblDoctors";
            lblDoctors.Size = new Size(400, 24);
            lblDoctors.TabIndex = 6;
            lblDoctors.Text = "Appointments per doctor (without cancelled)";
            lstDoctors.Location = new Point(20, 145);
            lstDoctors.Name = "lstDoctors";
            lstDoctors.Size = new Size(560, 284);
            lstDoctors.TabIndex = 7;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 450);
            Controls.Add(lblMonth);
            Controls.Add(cmbMonth);
            Controls.Add(lblYear);
            Controls.Add(nudYear);
            Controls.Add(btnShow);
            Controls.Add(lblTotal);
            Controls.Add(lblDoctors);
            Controls.Add(lstDoctors);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reports";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMonth;
        private ComboBox cmbMonth;
        private Label lblYear;
        private NumericUpDown nudYear;
        private Button btnShow;
        private Label lblTotal;
        private Label lblDoctors;
        private ListBox lstDoctors;
    }
}
