using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class AppointmentsForm : Form
    {
        private int selectedAppointmentId = 0;

        public AppointmentsForm()
        {
            InitializeComponent();

            cmbStatus.Items.AddRange(new object[] { "Scheduled", "Completed", "Cancelled" });
            cmbFilterStatus.Items.AddRange(
                new object[] { "All Statuses", "Scheduled", "Completed", "Cancelled" });
            cmbFilterStatus.SelectedIndex = 0;
            dtpFilterDate.Enabled = false;

            Load += AppointmentsForm_Load;
        }

        private void AppointmentsForm_Load(object? sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadAppointments();
            ClearInputs();
        }

        private static DataTable GetTable(string sql)
        {
            using var conn = Db.GetConnection();
            using var adapter = new SqlDataAdapter(sql, conn);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        private void LoadPatients()
        {
            try
            {
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientID";
                cmbPatient.DataSource = GetTable(
                    "SELECT PatientID, FullName FROM Patients ORDER BY FullName");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the patients.\n" + ex.Message);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                var table = GetTable("SELECT DoctorID, FullName FROM Doctors ORDER BY FullName");

                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorID";
                cmbDoctor.DataSource = table;

                // The filter has its own copy, with "All Doctors" at the top.
                var filterTable = table.Copy();
                var allRow = filterTable.NewRow();
                allRow["DoctorID"] = 0;
                allRow["FullName"] = "All Doctors";
                filterTable.Rows.InsertAt(allRow, 0);

                cmbFilterDoctor.DisplayMember = "FullName";
                cmbFilterDoctor.ValueMember = "DoctorID";
                cmbFilterDoctor.DataSource = filterTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the doctors.\n" + ex.Message);
            }
        }

        private void LoadAppointments()
        {
            try
            {
                dgvAppointments.DataSource = GetTable(
                    @"SELECT a.AppointmentID, a.PatientID, p.FullName AS PatientName,
                             a.DoctorID, d.FullName AS DoctorName,
                             a.AppointmentDate, a.Status, a.Notes
                      FROM Appointments a
                      JOIN Patients p ON p.PatientID = a.PatientID
                      JOIN Doctors d ON d.DoctorID = a.DoctorID
                      ORDER BY a.AppointmentDate DESC");
                dgvAppointments.Columns["AppointmentID"]!.Visible = false;
                dgvAppointments.Columns["PatientID"]!.Visible = false;
                dgvAppointments.Columns["DoctorID"]!.Visible = false;
                dgvAppointments.Columns["AppointmentDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the appointments.\n" + ex.Message);
            }
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // the header was clicked

            var row = (DataRowView)dgvAppointments.Rows[e.RowIndex].DataBoundItem!;

            selectedAppointmentId = (int)row["AppointmentID"];
            cmbPatient.SelectedValue = row["PatientID"];
            cmbDoctor.SelectedValue = row["DoctorID"];
            dtpAppointmentDate.Value = (DateTime)row["AppointmentDate"];
            cmbStatus.SelectedItem = row["Status"].ToString();
            txtNotes.Text = row["Notes"].ToString();   // an empty note gives ""
        }

        private bool ValidateInputs()
        {
            string error = "";

            if (cmbPatient.SelectedValue == null) error = "Please choose a patient.";
            else if (cmbDoctor.SelectedValue == null) error = "Please choose a doctor.";
            else if (cmbStatus.SelectedItem == null) error = "Please choose a status.";

            if (error == "") return true;

            MessageBox.Show(error);
            return false;
        }

        private bool IsSelected()
        {
            if (selectedAppointmentId != 0) return true;

            MessageBox.Show("Please select an appointment first.");
            return false;
        }

        // Add and Update send the same five values.
        private void AddValues(SqlCommand cmd)
        {
            string notes = txtNotes.Text.Trim();

            cmd.Parameters.AddWithValue("@patientId", cmbPatient.SelectedValue!);
            cmd.Parameters.AddWithValue("@doctorId", cmbDoctor.SelectedValue!);
            cmd.Parameters.AddWithValue("@date", dtpAppointmentDate.Value);
            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem!);
            cmd.Parameters.AddWithValue("@notes", notes == "" ? DBNull.Value : notes);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using var cmd = new SqlCommand(
                @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status, Notes)
                  VALUES (@patientId, @doctorId, @date, @status, @notes)");
            AddValues(cmd);
            Run(cmd, "Appointment added.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsSelected() || !ValidateInputs()) return;

            using var cmd = new SqlCommand(
                @"UPDATE Appointments
                  SET PatientID = @patientId, DoctorID = @doctorId,
                      AppointmentDate = @date, Status = @status, Notes = @notes
                  WHERE AppointmentID = @id");
            AddValues(cmd);
            cmd.Parameters.AddWithValue("@id", selectedAppointmentId);
            Run(cmd, "Appointment updated.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsSelected()) return;

            var answer = MessageBox.Show(
                "Delete this appointment?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            using var cmd = new SqlCommand("DELETE FROM Appointments WHERE AppointmentID = @id");
            cmd.Parameters.AddWithValue("@id", selectedAppointmentId);
            Run(cmd, "Appointment deleted.");
        }

        // Runs an add, update or delete, then refreshes the list.
        private void Run(SqlCommand cmd, string success)
        {
            try
            {
                using var conn = Db.GetConnection();
                cmd.Connection = conn;
                conn.Open();
                cmd.ExecuteNonQuery();

                LoadAppointments();
                ClearInputs();
                MessageBox.Show(success);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This appointment has a payment, so it can't be deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("The operation failed.\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            selectedAppointmentId = 0;
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
            dtpAppointmentDate.Value = DateTime.Now;
            txtNotes.Clear();
            dgvAppointments.ClearSelection();
        }

        private void ApplyFilters()
        {
            if (dgvAppointments.DataSource is not DataTable table) return;

            var filters = new List<string>();

            string search = txtSearch.Text.Trim();
            if (search != "")
                filters.Add($"PatientName LIKE '%{Db.EscapeSearch(search)}%'");

            if (cmbFilterDoctor.SelectedValue is int doctorId && doctorId > 0)
                filters.Add($"DoctorID = {doctorId}");

            if (cmbFilterStatus.SelectedIndex > 0)
                filters.Add($"Status = '{cmbFilterStatus.SelectedItem}'");

            if (chkFilterDate.Checked)
            {
                // Everything from midnight of that day up to the next midnight.
                var day = dtpFilterDate.Value.Date;
                string from = day.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                string to = day.AddDays(1).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                filters.Add($"AppointmentDate >= #{from}# AND AppointmentDate < #{to}#");
            }

            table.DefaultView.RowFilter = string.Join(" AND ", filters);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbFilterDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void dtpFilterDate_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void chkFilterDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpFilterDate.Enabled = chkFilterDate.Checked;
            ApplyFilters();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (cmbFilterDoctor.Items.Count > 0) cmbFilterDoctor.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndex = 0;
            chkFilterDate.Checked = false;
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
