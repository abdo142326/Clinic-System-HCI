using System.Data;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class PatientsForm : Form
    {
        private int selectedPatientId = 0;

        public PatientsForm()
        {
            InitializeComponent();
            dtpDateOfBirth.MaxDate = DateTime.Today;   // no birth dates in the future
            Load += PatientsForm_Load;
        }

        private void PatientsForm_Load(object? sender, EventArgs e)
        {
            LoadPatients();
            ClearInputs();
        }

        private void LoadPatients()
        {
            try
            {
                using var conn = Db.GetConnection();
                using var adapter = new SqlDataAdapter(
                    @"SELECT PatientID, FullName, Phone, Gender, DateOfBirth
                      FROM Patients
                      ORDER BY FullName", conn);
                var table = new DataTable();
                adapter.Fill(table);

                dgvPatients.DataSource = table;
                dgvPatients.Columns["PatientID"]!.Visible = false;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the patients.\n" + ex.Message);
            }
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // the header was clicked

            var row = (DataRowView)dgvPatients.Rows[e.RowIndex].DataBoundItem!;

            selectedPatientId = (int)row["PatientID"];
            txtFullName.Text = row["FullName"].ToString();
            txtPhone.Text = row["Phone"].ToString();
            dtpDateOfBirth.Value = (DateTime)row["DateOfBirth"];
            rdoMale.Checked = row["Gender"].ToString() == "Male";
            rdoFemale.Checked = row["Gender"].ToString() == "Female";
        }

        private bool ValidateInputs()
        {
            string phone = txtPhone.Text.Trim();
            string error = "";

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
                error = "Please enter the patient's name.";
            else if (phone.Length < 8 || !phone.All(char.IsDigit))
                error = "Phone must be digits only, at least 8.";
            else if (!rdoMale.Checked && !rdoFemale.Checked)
                error = "Please choose the gender.";

            if (error == "") return true;

            MessageBox.Show(error);
            return false;
        }

        private bool IsSelected()
        {
            if (selectedPatientId != 0) return true;

            MessageBox.Show("Please select a patient first.");
            return false;
        }

        // Add and Update send the same four values.
        private void AddValues(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@gender", rdoMale.Checked ? "Male" : "Female");
            cmd.Parameters.AddWithValue("@dateOfBirth", dtpDateOfBirth.Value.Date);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using var cmd = new SqlCommand(
                @"INSERT INTO Patients (FullName, Phone, Gender, DateOfBirth)
                  VALUES (@name, @phone, @gender, @dateOfBirth)");
            AddValues(cmd);
            Run(cmd, "Patient added.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsSelected() || !ValidateInputs()) return;

            using var cmd = new SqlCommand(
                @"UPDATE Patients
                  SET FullName = @name, Phone = @phone,
                      Gender = @gender, DateOfBirth = @dateOfBirth
                  WHERE PatientID = @id");
            AddValues(cmd);
            cmd.Parameters.AddWithValue("@id", selectedPatientId);
            Run(cmd, "Patient updated.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsSelected()) return;

            var answer = MessageBox.Show(
                "Delete this patient?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            using var cmd = new SqlCommand("DELETE FROM Patients WHERE PatientID = @id");
            cmd.Parameters.AddWithValue("@id", selectedPatientId);
            Run(cmd, "Patient deleted.");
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

                LoadPatients();
                ClearInputs();
                MessageBox.Show(success);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This patient has appointments, so they can't be deleted.");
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
            selectedPatientId = 0;
            txtFullName.Clear();
            txtPhone.Clear();
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            dgvPatients.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (dgvPatients.DataSource is not DataTable table) return;

            string search = txtSearch.Text.Trim();
            table.DefaultView.RowFilter =
                search == "" ? "" : $"FullName LIKE '%{Db.EscapeSearch(search)}%'";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }
    }
}
