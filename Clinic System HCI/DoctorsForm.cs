using System.Data;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class DoctorsForm : Form
    {
        private int selectedDoctorId = 0;
        public DoctorsForm()
        {
            InitializeComponent();
            Load += DoctorsForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += (s, e) => ClearInputs();
            txtName.MaxLength = 100;
            txtPhone.MaxLength = 20;
            dgvDoctors.CellClick += dgvDoctors_CellClick;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbFilterDepartment.SelectedIndexChanged += (s, e) => ApplyFilters();
            nudMaxFee.ValueChanged += (s, e) => ApplyFilters();
            btnReset.Click += btnReset_Click;
        }

        private void DoctorsForm_Load(object? sender, EventArgs e)
        {
            LoadDoctors();
            LoadDepartments();
            ApplyFilters();

        }

        private void LoadDoctors()
        {
            try
            {
                string sql = @"SELECT d.DoctorID, d.FullName, d.Phone, d.ConsultationFee,
                                      dp.Name AS Department, d.DepartmentID
                               FROM Doctors d
                               JOIN Departments dp ON dp.DepartmentID = d.DepartmentID
                               ORDER BY d.FullName";

                using var conn = Db.GetConnection();
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);

                dgvDoctors.DataSource = table;
                dgvDoctors.Columns["DoctorID"]!.Visible = false;
                dgvDoctors.Columns["DepartmentID"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the doctors.\n" + ex.Message);
            }
        }

        private void LoadDepartments()
        {
            try
            {
                using var conn = Db.GetConnection();
                using var adapter = new SqlDataAdapter(
                    "SELECT DepartmentID, Name FROM Departments ORDER BY Name", conn);
                var table = new DataTable();
                adapter.Fill(table);

                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "DepartmentID";
                cmbDepartment.DataSource = table;
                cmbDepartment.SelectedIndex = -1;

                var filterTable = table.Copy();
                var allRow = filterTable.NewRow();
                allRow["DepartmentID"] = 0;
                allRow["Name"] = "All departments";
                filterTable.Rows.InsertAt(allRow, 0);

                cmbFilterDepartment.DisplayMember = "Name";
                cmbFilterDepartment.ValueMember = "DepartmentID";
                cmbFilterDepartment.DataSource = filterTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the departments.\n" + ex.Message);
            }
        }

        private void ClearInputs()
        {
            selectedDoctorId = 0;
            txtName.Clear();
            txtPhone.Clear();
            nudFee.Value = 0;
            cmbDepartment.SelectedIndex = -1;
            dgvDoctors.ClearSelection();
            txtName.Focus();
        }

        private bool ValidateInputs()
        {
            string phone = txtPhone.Text.Trim();
            string error = "";

            if (string.IsNullOrWhiteSpace(txtName.Text))
                error = "Please enter the doctor's name.";
            else if (phone.Length < 8 || !phone.All(char.IsDigit))
                error = "Phone must be digits only, at least 8.";
            else if (cmbDepartment.SelectedValue == null)
                error = "Please choose a department.";

            if (error == "") return true;

            MessageBox.Show(error);
            return false;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using var conn = Db.GetConnection();
                using var cmd = new SqlCommand(
                    @"INSERT INTO Doctors (FullName, Phone, ConsultationFee, DepartmentID)
              VALUES (@name, @phone, @fee, @departmentId)", conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@fee", nudFee.Value);
                cmd.Parameters.AddWithValue("@departmentId", cmbDepartment.SelectedValue!);

                conn.Open();
                cmd.ExecuteNonQuery();

                LoadDoctors();
                ClearInputs();
                MessageBox.Show("Doctor added.");
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Another doctor already uses this phone number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the doctor.\n" + ex.Message);
            }
        }

        private void dgvDoctors_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // the header was clicked

            var row = (DataRowView)dgvDoctors.Rows[e.RowIndex].DataBoundItem!;

            selectedDoctorId = (int)row["DoctorID"];
            txtName.Text = row["FullName"].ToString();
            txtPhone.Text = row["Phone"].ToString();
            nudFee.Value = (decimal)row["ConsultationFee"];
            cmbDepartment.SelectedValue = row["DepartmentID"];
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedDoctorId == 0)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }
            if (!ValidateInputs()) return;

            try
            {
                using var conn = Db.GetConnection();
                using var cmd = new SqlCommand(
                    @"UPDATE Doctors
              SET FullName = @name, Phone = @phone,
                  ConsultationFee = @fee, DepartmentID = @departmentId
              WHERE DoctorID = @id", conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@fee", nudFee.Value);
                cmd.Parameters.AddWithValue("@departmentId", cmbDepartment.SelectedValue!);
                cmd.Parameters.AddWithValue("@id", selectedDoctorId);

                conn.Open();
                cmd.ExecuteNonQuery();

                LoadDoctors();
                ClearInputs();
                MessageBox.Show("Doctor updated.");
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("Another doctor already uses this phone number.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the doctor.\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedDoctorId == 0)
            {
                MessageBox.Show("Please select a doctor first.");
                return;
            }

            var answer = MessageBox.Show(
                "Delete " + txtName.Text + "?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            try
            {
                using var conn = Db.GetConnection();
                using var cmd = new SqlCommand(
                    "DELETE FROM Doctors WHERE DoctorID = @id", conn);
                cmd.Parameters.AddWithValue("@id", selectedDoctorId);

                conn.Open();
                cmd.ExecuteNonQuery();

                LoadDoctors();
                ClearInputs();
                MessageBox.Show("Doctor deleted.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This doctor has appointments, so they can't be deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the doctor.\n" + ex.Message);
            }
        }
        private void ApplyFilters()
        {
            if (dgvDoctors.DataSource is not DataTable table) return;

            string maxFee = nudMaxFee.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string filter = $"ConsultationFee <= {maxFee}";

            string search = txtSearch.Text.Trim();
            if (search != "")
                filter += $" AND FullName LIKE '%{EscapeSearch(search)}%'";

            if (cmbFilterDepartment.SelectedValue is int departmentId && departmentId > 0)
                filter += $" AND DepartmentID = {departmentId}";

            table.DefaultView.RowFilter = filter;
        }

        private static string EscapeSearch(string text)
        {
            var result = new System.Text.StringBuilder();
            foreach (char c in text)
            {
                if (c == '\'') result.Append("''");
                else if (c is '[' or ']' or '%' or '*') result.Append('[').Append(c).Append(']');
                else result.Append(c);
            }
            return result.ToString();
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterDepartment.SelectedIndex = 0;
            nudMaxFee.Value = nudMaxFee.Maximum;
        }
    }
}