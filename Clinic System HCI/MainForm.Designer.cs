namespace Clinic_System_HCI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDoctors = new Button();
            btnPatients = new Button();
            btnDepartments = new Button();
            btnAppointments = new Button();
            btnPayments = new Button();
            btnReports = new Button();
            SuspendLayout();
            // 
            // btnDoctors
            // 
            btnDoctors.Location = new Point(12, 12);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(134, 50);
            btnDoctors.TabIndex = 0;
            btnDoctors.Text = "Doctors";
            btnDoctors.UseVisualStyleBackColor = true;
            btnDoctors.Click += btnDoctors_Click;
            // 
            // btnPatients
            // 
            btnPatients.Location = new Point(12, 68);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(134, 50);
            btnPatients.TabIndex = 1;
            btnPatients.Text = "Patients";
            btnPatients.UseVisualStyleBackColor = true;
            btnPatients.Click += btnPatients_Click;
            // 
            // btnDepartments
            // 
            btnDepartments.Location = new Point(12, 124);
            btnDepartments.Name = "btnDepartments";
            btnDepartments.Size = new Size(134, 53);
            btnDepartments.TabIndex = 2;
            btnDepartments.Text = "Departments";
            btnDepartments.UseVisualStyleBackColor = true;
            btnDepartments.Click += btnDepartments_Click;
            // 
            // btnAppointments
            // 
            btnAppointments.Location = new Point(12, 183);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(134, 49);
            btnAppointments.TabIndex = 3;
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = true;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnPayments
            // 
            btnPayments.Location = new Point(12, 238);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(134, 47);
            btnPayments.TabIndex = 4;
            btnPayments.Text = "Payments";
            btnPayments.UseVisualStyleBackColor = true;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(12, 291);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(134, 53);
            btnReports.TabIndex = 5;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReports);
            Controls.Add(btnPayments);
            Controls.Add(btnAppointments);
            Controls.Add(btnDepartments);
            Controls.Add(btnPatients);
            Controls.Add(btnDoctors);
            Name = "MainForm";
            Text = "Clinic System";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnDoctors;
        private Button btnPatients;
        private Button btnDepartments;
        private Button btnAppointments;
        private Button btnPayments;
        private Button btnReports;
    }
}
