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
            lblOverview = new Label();
            lblDoctorCount = new Label();
            lblPatientCount = new Label();
            lblTodayAppointments = new Label();
            lblMonthRevenue = new Label();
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
            // lblOverview
            // 
            lblOverview.AutoSize = true;
            lblOverview.Font = new Font("Segoe UI", 14F);
            lblOverview.Location = new Point(200, 20);
            lblOverview.Name = "lblOverview";
            lblOverview.TabIndex = 6;
            lblOverview.Text = "Clinic overview";
            // 
            // lblDoctorCount
            // 
            lblDoctorCount.AutoSize = true;
            lblDoctorCount.Font = new Font("Segoe UI", 11F);
            lblDoctorCount.Location = new Point(200, 80);
            lblDoctorCount.Name = "lblDoctorCount";
            lblDoctorCount.TabIndex = 7;
            lblDoctorCount.Text = "Doctors: -";
            // 
            // lblPatientCount
            // 
            lblPatientCount.AutoSize = true;
            lblPatientCount.Font = new Font("Segoe UI", 11F);
            lblPatientCount.Location = new Point(200, 125);
            lblPatientCount.Name = "lblPatientCount";
            lblPatientCount.TabIndex = 8;
            lblPatientCount.Text = "Patients: -";
            // 
            // lblTodayAppointments
            // 
            lblTodayAppointments.AutoSize = true;
            lblTodayAppointments.Font = new Font("Segoe UI", 11F);
            lblTodayAppointments.Location = new Point(200, 170);
            lblTodayAppointments.Name = "lblTodayAppointments";
            lblTodayAppointments.TabIndex = 9;
            lblTodayAppointments.Text = "Today's appointments: -";
            // 
            // lblMonthRevenue
            // 
            lblMonthRevenue.AutoSize = true;
            lblMonthRevenue.Font = new Font("Segoe UI", 11F);
            lblMonthRevenue.Location = new Point(200, 215);
            lblMonthRevenue.Name = "lblMonthRevenue";
            lblMonthRevenue.TabIndex = 10;
            lblMonthRevenue.Text = "This month's revenue: -";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 360);
            Controls.Add(btnReports);
            Controls.Add(btnPayments);
            Controls.Add(btnAppointments);
            Controls.Add(btnDepartments);
            Controls.Add(btnPatients);
            Controls.Add(btnDoctors);
            Controls.Add(lblOverview);
            Controls.Add(lblDoctorCount);
            Controls.Add(lblPatientCount);
            Controls.Add(lblTodayAppointments);
            Controls.Add(lblMonthRevenue);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDoctors;
        private Button btnPatients;
        private Button btnDepartments;
        private Button btnAppointments;
        private Button btnPayments;
        private Button btnReports;
        private Label lblOverview;
        private Label lblDoctorCount;
        private Label lblPatientCount;
        private Label lblTodayAppointments;
        private Label lblMonthRevenue;
    }
}
