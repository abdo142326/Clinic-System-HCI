using System.Data;
using Microsoft.Data.SqlClient;

namespace Clinic_System_HCI
{
    public partial class PaymentsForm : Form
    {
        private int selectedId = 0;

        public PaymentsForm()
        {
            InitializeComponent();
            nudAmount.DecimalPlaces = 2;
            nudAmount.Maximum = 100000;
            cmbAppointment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethod.Items.AddRange(new object[] { "Cash", "Card" });
            dgvPayments.ReadOnly = true;
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.MultiSelect = false;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Load += PaymentsForm_Load;
            dgvPayments.CellClick += dgvPayments_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();
            txtSearch.TextChanged += (s, e) => ApplySearch();
            btnReset.Click += (s, e) => txtSearch.Clear();
        }

        private void PaymentsForm_Load(object? sender, EventArgs e)
        {
            LoadAppointments();
            LoadPayments();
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

        private void LoadAppointments()
        {
            try
            {
                cmbAppointment.DisplayMember = "Info";
                cmbAppointment.ValueMember = "AppointmentID";
                cmbAppointment.DataSource = GetTable(
                    @"SELECT a.AppointmentID,
                             p.FullName + ' - ' + FORMAT(a.AppointmentDate, 'yyyy-MM-dd HH:mm') AS Info
                      FROM Appointments a
                      JOIN Patients p ON p.PatientID = a.PatientID
                      ORDER BY a.AppointmentDate DESC");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the appointments.\n" + ex.Message);
            }
        }

        private void LoadPayments()
        {
            try
            {
                dgvPayments.DataSource = GetTable(
                    @"SELECT pay.PaymentID, pay.AppointmentID, p.FullName AS Patient,
                             a.AppointmentDate, pay.Amount, pay.PaymentDate, pay.Method
                      FROM Payments pay
                      JOIN Appointments a ON a.AppointmentID = pay.AppointmentID
                      JOIN Patients p ON p.PatientID = a.PatientID
                      ORDER BY pay.PaymentDate DESC");
                dgvPayments.Columns["PaymentID"]!.Visible = false;
                dgvPayments.Columns["AppointmentID"]!.Visible = false;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the payments.\n" + ex.Message);
            }
        }

        private void dgvPayments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = (DataRowView)dgvPayments.Rows[e.RowIndex].DataBoundItem!;
            selectedId = (int)row["PaymentID"];
            cmbAppointment.SelectedValue = row["AppointmentID"];
            nudAmount.Value = (decimal)row["Amount"];
            dtpDate.Value = (DateTime)row["PaymentDate"];
            cmbMethod.SelectedItem = row["Method"].ToString();
        }

        private bool ValidateInputs()
        {
            string error = "";
            if (cmbAppointment.SelectedValue == null) error = "Please choose an appointment.";
            else if (nudAmount.Value <= 0) error = "Amount must be greater than zero.";
            else if (cmbMethod.SelectedItem == null) error = "Please choose a payment method.";

            if (error == "") return true;
            MessageBox.Show(error);
            return false;
        }

        private void AddValues(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@appointmentId", cmbAppointment.SelectedValue!);
            cmd.Parameters.AddWithValue("@amount", nudAmount.Value);
            cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
            cmd.Parameters.AddWithValue("@method", cmbMethod.SelectedItem!);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            using var cmd = new SqlCommand(
                @"INSERT INTO Payments (AppointmentID, Amount, PaymentDate, Method)
                  VALUES (@appointmentId, @amount, @date, @method)");
            AddValues(cmd);
            Run(cmd, "Payment added.");
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!IsSelected() || !ValidateInputs()) return;
            using var cmd = new SqlCommand(
                @"UPDATE Payments SET AppointmentID = @appointmentId, Amount = @amount,
                  PaymentDate = @date, Method = @method WHERE PaymentID = @id");
            AddValues(cmd);
            cmd.Parameters.AddWithValue("@id", selectedId);
            Run(cmd, "Payment updated.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsSelected()) return;
            var answer = MessageBox.Show("Delete this payment?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            using var cmd = new SqlCommand("DELETE FROM Payments WHERE PaymentID = @id");
            cmd.Parameters.AddWithValue("@id", selectedId);
            Run(cmd, "Payment deleted.");
        }

        private void Run(SqlCommand cmd, string success)
        {
            try
            {
                using var conn = Db.GetConnection();
                cmd.Connection = conn;
                conn.Open();
                cmd.ExecuteNonQuery();
                LoadPayments();
                ClearInputs();
                MessageBox.Show(success);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The operation failed.\n" + ex.Message);
            }
        }

        private bool IsSelected()
        {
            if (selectedId != 0) return true;
            MessageBox.Show("Please select a payment first.");
            return false;
        }

        private void ClearInputs()
        {
            selectedId = 0;
            cmbAppointment.SelectedIndex = -1;
            cmbMethod.SelectedIndex = -1;
            nudAmount.Value = 0;
            dtpDate.Value = DateTime.Today;
            dgvPayments.ClearSelection();
        }

        private void ApplySearch()
        {
            if (dgvPayments.DataSource is not DataTable table) return;
            string text = txtSearch.Text.Trim().Replace("[", "[[]")
                .Replace("%", "[%]").Replace("*", "[*]").Replace("'", "''");
            table.DefaultView.RowFilter = text == "" ? "" : $"Patient LIKE '%{text}%'";
        }
    }
}
