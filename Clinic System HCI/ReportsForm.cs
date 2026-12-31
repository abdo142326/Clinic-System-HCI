using System.Data;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int m = 1; m <= 12; m++) cmbMonth.Items.Add(m);
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
            nudYear.Minimum = 2000;
            nudYear.Maximum = 2100;
            nudYear.Value = DateTime.Today.Year;
            btnShow.Click += btnShow_Click;
        }

        private void btnShow_Click(object? sender, EventArgs e)
        {
            var from = new DateTime((int)nudYear.Value, cmbMonth.SelectedIndex + 1, 1);
            var to = from.AddMonths(1);

            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                using var totalCmd = new SqlCommand(
                    @"SELECT ISNULL(SUM(Amount), 0) FROM Payments
                      WHERE PaymentDate >= @from AND PaymentDate < @to", conn);
                totalCmd.Parameters.AddWithValue("@from", from);
                totalCmd.Parameters.AddWithValue("@to", to);
                decimal total = (decimal)totalCmd.ExecuteScalar()!;
                lblTotal.Text = "Total revenue: " + total.ToString("N2");

                using var countCmd = new SqlCommand(
                    @"SELECT d.FullName, COUNT(*) AS Total
                      FROM Appointments a
                      JOIN Doctors d ON d.DoctorID = a.DoctorID
                      WHERE a.AppointmentDate >= @from AND a.AppointmentDate < @to
                        AND a.Status <> 'Cancelled'
                      GROUP BY d.DoctorID, d.FullName
                      ORDER BY Total DESC", conn);
                countCmd.Parameters.AddWithValue("@from", from);
                countCmd.Parameters.AddWithValue("@to", to);

                lstDoctors.Items.Clear();
                using var reader = countCmd.ExecuteReader();
                while (reader.Read())
                    lstDoctors.Items.Add($"{reader["FullName"]}: {reader["Total"]} appointments");

                if (lstDoctors.Items.Count == 0)
                    lstDoctors.Items.Add("No appointments in this month.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create the report.\n" + ex.Message);
            }
        }
    }
}
