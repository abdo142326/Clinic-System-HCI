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
    public partial class PatientsForm : Form
    {
        public PatientsForm()
        {
            InitializeComponent();
            LoadPatients();
        }
        private void AddPatient()
        {
            if (txtFullName.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                (!rdoMale.Checked && !rdoFemale.Checked))
            {
                MessageBox.Show("Please fill in all patient information.");
                return;
            }

            string gender = rdoMale.Checked ? "Male" : "Female";

            using (SqlConnection con = Db.GetConnection())
            {
                string query = @"INSERT INTO Patients
                         (FullName, Phone, Gender, DateOfBirth)
                         VALUES (@FullName, @Phone, @Gender, @DateOfBirth)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateOfBirth.Value.Date);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Patient added successfully!");

            LoadPatients();
        }
        private void LoadPatients()
        {
            using (SqlConnection con = Db.GetConnection())
            {
                string query = "SELECT PatientID, FullName, Phone, Gender, DateOfBirth FROM Patients";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable table = new DataTable();

                adapter.Fill(table);

                dgvPatients.DataSource = table;
            }
        }
        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void lblDateOfBirth_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                AddPatient();
            }
        }
        private void UpdatePatient()
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            if (txtFullName.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                (!rdoMale.Checked && !rdoFemale.Checked))
            {
                MessageBox.Show("Please fill in all patient information.");
                return;
            }

            int patientID = Convert.ToInt32(
                dgvPatients.CurrentRow.Cells["PatientID"].Value);

            string gender = rdoMale.Checked ? "Male" : "Female";

            using (SqlConnection con = Db.GetConnection())
            {
                string query = @"UPDATE Patients
                         SET FullName = @FullName,
                             Phone = @Phone,
                             Gender = @Gender,
                             DateOfBirth = @DateOfBirth
                         WHERE PatientID = @PatientID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateOfBirth.Value.Date);
                cmd.Parameters.AddWithValue("@PatientID", patientID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Patient updated successfully!");

            LoadPatients();
        }
        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPatients.Rows[e.RowIndex];

            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();

            dtpDateOfBirth.Value = Convert.ToDateTime(
                row.Cells["DateOfBirth"].Value);

            string gender = row.Cells["Gender"].Value.ToString();

            rdoMale.Checked = gender == "Male";
            rdoFemale.Checked = gender == "Female";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdatePatient();
        }
        private void DeletePatient()
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            int patientID = Convert.ToInt32(
                dgvPatients.CurrentRow.Cells["PatientID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = Db.GetConnection())
                {
                    string query = "DELETE FROM Patients WHERE PatientID = @PatientID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@PatientID", patientID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Patient deleted successfully!");

                LoadPatients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeletePatient();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtPhone.Clear();

            dtpDateOfBirth.Value = DateTime.Today;

            rdoMale.Checked = false;
            rdoFemale.Checked = false;

            dgvPatients.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable table = dgvPatients.DataSource as DataTable;

            if (table != null)
            {
                string searchText = txtSearch.Text.Replace("'", "''");

                table.DefaultView.RowFilter =
                    $"FullName LIKE '%{searchText}%'";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }
    }


}
