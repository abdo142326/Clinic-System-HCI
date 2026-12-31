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
            lblAppointment.Location = new Point(20, 420);
            lblAppointment.Name = "lblAppointment";
            lblAppointment.Size = new Size(110, 24);
            lblAppointment.TabIndex = 4;
            lblAppointment.Text = "Appointment";
            cmbAppointment.Location = new Point(20, 445);
            cmbAppointment.Name = "cmbAppointment";
            cmbAppointment.Size = new Size(320, 28);
            cmbAppointment.TabIndex = 5;
            lblAmount.Location = new Point(360, 420);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(110, 24);
            lblAmount.TabIndex = 6;
            lblAmount.Text = "Amount";
            nudAmount.Location = new Point(360, 445);
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(130, 27);
            nudAmount.TabIndex = 7;
            lblDate.Location = new Point(510, 420);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(110, 24);
            lblDate.TabIndex = 8;
            lblDate.Text = "Payment date";
            dtpDate.Location = new Point(510, 445);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(170, 27);
            dtpDate.TabIndex = 9;
            lblMethod.Location = new Point(700, 420);
            lblMethod.Name = "lblMethod";
            lblMethod.Size = new Size(110, 24);
            lblMethod.TabIndex = 10;
            lblMethod.Text = "Method";
            cmbMethod.Location = new Point(700, 445);
            cmbMethod.Name = "cmbMethod";
            cmbMethod.Size = new Size(180, 28);
            cmbMethod.TabIndex = 11;
            btnAdd.Location = new Point(20, 495);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnUpdate.Location = new Point(130, 495);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 36);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnDelete.Location = new Point(240, 495);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnClear.Location = new Point(350, 495);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 36);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            lblSearch.Location = new Point(20, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(150, 24);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Patient name";
            txtSearch.Location = new Point(20, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 1;
            btnReset.Location = new Point(290, 34);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 36);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            dgvPayments.Location = new Point(20, 85);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.Size = new Size(860, 320);
            dgvPayments.TabIndex = 3;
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
