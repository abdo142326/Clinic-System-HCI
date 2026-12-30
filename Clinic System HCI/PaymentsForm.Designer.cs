namespace Clinic_System_HCI
{
    partial class PaymentsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAppointment = new Label();
            cmbAppointment = new ComboBox();
            lblAmount = new Label();
            nudAmount = new NumericUpDown();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblMethod = new Label();
            cmbMethod = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnReset = new Button();
            dgvPayments = new DataGridView();
            SuspendLayout();
            lblAppointment.Location = new Point(20, 23);
            lblAppointment.Name = "lblAppointment";
            lblAppointment.Size = new Size(110, 24);
            lblAppointment.TabIndex = 0;
            lblAppointment.Text = "Appointment";
            cmbAppointment.Location = new Point(140, 20);
            cmbAppointment.Name = "cmbAppointment";
            cmbAppointment.Size = new Size(320, 28);
            cmbAppointment.TabIndex = 1;
            lblAmount.Location = new Point(20, 61);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(110, 24);
            lblAmount.TabIndex = 2;
            lblAmount.Text = "Amount";
            nudAmount.Location = new Point(140, 58);
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(150, 27);
            nudAmount.TabIndex = 3;
            lblDate.Location = new Point(20, 99);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(110, 24);
            lblDate.TabIndex = 4;
            lblDate.Text = "Payment date";
            dtpDate.Location = new Point(140, 96);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(320, 27);
            dtpDate.TabIndex = 5;
            lblMethod.Location = new Point(20, 137);
            lblMethod.Name = "lblMethod";
            lblMethod.Size = new Size(110, 24);
            lblMethod.TabIndex = 6;
            lblMethod.Text = "Method";
            cmbMethod.Location = new Point(140, 134);
            cmbMethod.Name = "cmbMethod";
            cmbMethod.Size = new Size(150, 28);
            cmbMethod.TabIndex = 7;
            btnAdd.Location = new Point(20, 175);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnUpdate.Location = new Point(130, 175);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 36);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnDelete.Location = new Point(240, 175);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnClear.Location = new Point(350, 175);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 36);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            lblSearch.Location = new Point(20, 233);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(110, 24);
            lblSearch.TabIndex = 12;
            lblSearch.Text = "Patient name";
            txtSearch.Location = new Point(140, 230);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 13;
            btnReset.Location = new Point(400, 225);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 36);
            btnReset.TabIndex = 14;
            btnReset.Text = "Reset";
            dgvPayments.Location = new Point(20, 275);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.Size = new Size(860, 255);
            dgvPayments.TabIndex = 15;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(lblAppointment);
            Controls.Add(cmbAppointment);
            Controls.Add(lblAmount);
            Controls.Add(nudAmount);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblMethod);
            Controls.Add(cmbMethod);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnReset);
            Controls.Add(dgvPayments);
            Name = "PaymentsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Payments";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppointment;
        private ComboBox cmbAppointment;
        private Label lblAmount;
        private NumericUpDown nudAmount;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblMethod;
        private ComboBox cmbMethod;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnReset;
        private DataGridView dgvPayments;
    }
}
