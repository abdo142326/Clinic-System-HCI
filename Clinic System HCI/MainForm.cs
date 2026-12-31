using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadOverview();
        }

        private void LoadOverview()
        {
            try
            {
                var today = DateTime.Today;
                var monthStart = new DateTime(today.Year, today.Month, 1);

                using var conn = Db.GetConnection();
                using var cmd = new SqlCommand(
                    @"SELECT
                        (SELECT COUNT(*) FROM Doctors) AS Doctors,
                        (SELECT COUNT(*) FROM Patients) AS Patients,
                        (SELECT COUNT(*) FROM Appointments
                         WHERE AppointmentDate >= @today AND AppointmentDate < @tomorrow
                           AND Status <> 'Cancelled') AS TodayAppointments,
                        (SELECT ISNULL(SUM(Amount), 0) FROM Payments
                         WHERE PaymentDate >= @monthStart AND PaymentDate < @nextMonth) AS MonthRevenue", conn);
                cmd.Parameters.AddWithValue("@today", today);
                cmd.Parameters.AddWithValue("@tomorrow", today.AddDays(1));
                cmd.Parameters.AddWithValue("@monthStart", monthStart);
                cmd.Parameters.AddWithValue("@nextMonth", monthStart.AddMonths(1));

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return;

                lblDoctorCount.Text = $"Doctors: {reader["Doctors"]}";
                lblPatientCount.Text = $"Patients: {reader["Patients"]}";
                lblTodayAppointments.Text = $"Today's appointments: {reader["TodayAppointments"]}";
                lblMonthRevenue.Text = $"This month's revenue: {reader["MonthRevenue"]:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to the database.\n" + ex.Message);
            }
        }

        // Opens a form, then refreshes the numbers when it closes.
        private void OpenForm(Form form)
        {
            using (form) form.ShowDialog();
            LoadOverview();
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            OpenForm(new DoctorsForm());
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            OpenForm(new PatientsForm());
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            OpenForm(new DepartmentsForm());
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            OpenForm(new AppointmentsForm());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            OpenForm(new PaymentsForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenForm(new ReportsForm());
        }
    }
}
