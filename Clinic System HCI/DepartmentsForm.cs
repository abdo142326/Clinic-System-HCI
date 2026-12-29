using System.Data;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class DepartmentsForm : Form
    {
        private int selectedId = 0;

        public DepartmentsForm()
        {
            InitializeComponent();
            txtName.MaxLength = 100;
            dgvDepartments.ReadOnly = true;
            dgvDepartments.AllowUserToAddRows = false;
            dgvDepartments.MultiSelect = false;
            dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Load += (s, e) => LoadDepartments();
            dgvDepartments.CellClick += dgvDepartments_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();
            txtSearch.TextChanged += (s, e) => ApplySearch();
            btnReset.Click += (s, e) => txtSearch.Clear();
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
                dgvDepartments.DataSource = table;
                dgvDepartments.Columns["DepartmentID"]!.Visible = false;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the departments.\n" + ex.Message);
            }
        }

        private void dgvDepartments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = (DataRowView)dgvDepartments.Rows[e.RowIndex].DataBoundItem!;
            selectedId = (int)row["DepartmentID"];
            txtName.Text = row["Name"].ToString();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            using var cmd = new SqlCommand("INSERT INTO Departments (Name) VALUES (@name)");
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
            Run(cmd, "Department added.");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsSelected() || !ValidateInputs()) return;
            using var cmd = new SqlCommand(
                "UPDATE Departments SET Name = @name WHERE DepartmentID = @id");
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@id", selectedId);
            Run(cmd, "Department updated.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsSelected()) return;
            var answer = MessageBox.Show("Delete this department?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            using var cmd = new SqlCommand("DELETE FROM Departments WHERE DepartmentID = @id");
            cmd.Parameters.AddWithValue("@id", selectedId);
            Run(cmd, "Department deleted.");
        }

        private void Run(SqlCommand cmd, string success)
        {
            try
            {
                using var conn = Db.GetConnection();
                cmd.Connection = conn;
                conn.Open();
                cmd.ExecuteNonQuery();
                LoadDepartments();
                ClearInputs();
                MessageBox.Show(success);
            }
            catch (SqlException ex) when (ex.Number is 2627 or 2601)
            {
                MessageBox.Show("A department with this name already exists.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This department has doctors, so it can't be deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("The operation failed.\n" + ex.Message);
            }
        }

        private bool IsSelected()
        {
            if (selectedId != 0) return true;
            MessageBox.Show("Please select a department first.");
            return false;
        }

        private bool ValidateInputs()
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text)) return true;
            MessageBox.Show("Please enter the department name.");
            return false;
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtName.Clear();
            dgvDepartments.ClearSelection();
        }

        private void ApplySearch()
        {
            if (dgvDepartments.DataSource is not DataTable table) return;
            string text = txtSearch.Text.Trim().Replace("[", "[[]")
                .Replace("%", "[%]").Replace("*", "[*]").Replace("'", "''");
            table.DefaultView.RowFilter = text == "" ? "" : $"Name LIKE '%{text}%'";
        }
    }
}
