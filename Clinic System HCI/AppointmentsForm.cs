using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_System_HCI
{
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();

            cmbStatus.Items.Add("Scheduled");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Cancelled");

            cmbStatus.SelectedIndex = 0;

            LoadPatients();
            LoadDoctors();
            cmbFilterDoctor.Items.Add("All Doctors");
            LoadFilterDoctors();
            cmbFilterDoctor.SelectedIndex = 0;

            cmbFilterStatus.Items.Add("All Statuses");
            cmbFilterStatus.Items.Add("Scheduled");
            cmbFilterStatus.Items.Add("Completed");
            cmbFilterStatus.Items.Add("Cancelled");
            cmbFilterStatus.SelectedIndex = 0;

            dtpFilterDate.Enabled = false;

            LoadAppointments();
        }

        private void LoadPatients()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                string query = "SELECT PatientID, FullName FROM Patients";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbPatient.DataSource = table;
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientID";
            }
        }

        private void LoadDoctors()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                string query = "SELECT DoctorID, FullName FROM Doctors";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDoctor.DataSource = table;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorID";
            }
        }
        private void LoadFilterDoctors()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                string query = "SELECT FullName FROM Doctors";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbFilterDoctor.Items.Add(reader["FullName"].ToString());
                }
            }
        }

        private void LoadAppointments()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                string query = @"
            SELECT
                A.AppointmentID,
                A.PatientID,
                P.FullName AS PatientName,
                A.DoctorID,
                D.FullName AS DoctorName,
                A.AppointmentDate,
                A.Status,
                A.Notes
            FROM Appointments A
            INNER JOIN Patients P ON A.PatientID = P.PatientID
            INNER JOIN Doctors D ON A.DoctorID = D.DoctorID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();

                adapter.Fill(table);

                dgvAppointments.DataSource = table;

            }
        }
        private void ApplyAppointmentFilters()
        {
            DataTable table = dgvAppointments.DataSource as DataTable;

            if (table == null)
                return;

            List<string> filters = new List<string>();

            // Patient name search
            string searchText = txtSearch.Text.Replace("'", "''");

            if (searchText != "")
                filters.Add($"PatientName LIKE '%{searchText}%'");

            // Doctor filter
            if (cmbFilterDoctor.SelectedIndex > 0)
            {
                string doctor = cmbFilterDoctor.Text.Replace("'", "''");
                filters.Add($"DoctorName = '{doctor}'");
            }

            // Status filter
            if (cmbFilterStatus.SelectedIndex > 0)
            {
                string status = cmbFilterStatus.Text.Replace("'", "''");
                filters.Add($"Status = '{status}'");
            }

            // Date filter
            if (chkFilterDate.Checked)
            {
                DateTime selectedDate = dtpFilterDate.Value.Date;

                string start = selectedDate.ToString("MM/dd/yyyy");
                string end = selectedDate.AddDays(1).ToString("MM/dd/yyyy");

                filters.Add($"AppointmentDate >= #{start}# AND AppointmentDate < #{end}#");
            }

            table.DefaultView.RowFilter = string.Join(" AND ", filters);
        }

        private void lblAppointmentDate_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null ||
                cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a patient, doctor, and status.");
                return;
            }

            using (SqlConnection con = Db.GetConnection())
            {
                string query = @"INSERT INTO Appointments
                         (PatientID, DoctorID, AppointmentDate, Status, Notes)
                         VALUES
                         (@PatientID, @DoctorID, @AppointmentDate, @Status, @Notes)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PatientID", cmbPatient.SelectedValue);
                cmd.Parameters.AddWithValue("@DoctorID", cmbDoctor.SelectedValue);
                cmd.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value);
                cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Notes",
                    string.IsNullOrWhiteSpace(txtNotes.Text)
                    ? DBNull.Value
                    : txtNotes.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Appointment added successfully!");

            LoadAppointments();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            if (cmbPatient.SelectedValue == null ||
                cmbDoctor.SelectedValue == null ||
                cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select all required information.");
                return;
            }

            int appointmentID = Convert.ToInt32(
                dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            using (SqlConnection con = Db.GetConnection())
            {
                string query = @"UPDATE Appointments
                         SET PatientID = @PatientID,
                             DoctorID = @DoctorID,
                             AppointmentDate = @AppointmentDate,
                             Status = @Status,
                             Notes = @Notes
                         WHERE AppointmentID = @AppointmentID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PatientID", cmbPatient.SelectedValue);
                cmd.Parameters.AddWithValue("@DoctorID", cmbDoctor.SelectedValue);
                cmd.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value);
                cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Notes",
                    string.IsNullOrWhiteSpace(txtNotes.Text)
                    ? DBNull.Value
                    : txtNotes.Text.Trim());
                cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Appointment updated successfully!");

            LoadAppointments();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null)
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            int appointmentID = Convert.ToInt32(
                dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this appointment?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    string query = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Appointment deleted successfully!");

                LoadAppointments();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (cmbPatient.Items.Count > 0)
                cmbPatient.SelectedIndex = 0;

            if (cmbDoctor.Items.Count > 0)
                cmbDoctor.SelectedIndex = 0;

            cmbStatus.SelectedIndex = 0;

            dtpAppointmentDate.Value = DateTime.Now;

            txtNotes.Clear();

            dgvAppointments.ClearSelection();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];

            cmbPatient.SelectedValue = Convert.ToInt32(row.Cells["PatientID"].Value);

            cmbDoctor.SelectedValue = Convert.ToInt32(row.Cells["DoctorID"].Value);

            dtpAppointmentDate.Value = Convert.ToDateTime(
                row.Cells["AppointmentDate"].Value);

            cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            txtNotes.Text = row.Cells["Notes"].Value == DBNull.Value
                ? ""
                : row.Cells["Notes"].Value.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyAppointmentFilters();
        }
        private void cmbFilterDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyAppointmentFilters();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyAppointmentFilters();
        }

        private void dtpFilterDate_ValueChanged(object sender, EventArgs e)
        {
            ApplyAppointmentFilters();
        }

        private void chkFilterDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpFilterDate.Enabled = chkFilterDate.Checked;
            ApplyAppointmentFilters();
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            cmbFilterDoctor.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndex = 0;

            chkFilterDate.Checked = false;

            ApplyAppointmentFilters();
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}