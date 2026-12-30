namespace Clinic_System_HCI
{
    partial class AppointmentsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvAppointments = new DataGridView();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnReset = new Button();
            lblPatient = new Label();
            lblDoctor = new Label();
            cmbPatient = new ComboBox();
            cmbDoctor = new ComboBox();
            lblAppointmentDate = new Label();
            dtpAppointmentDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblFilterDoctor = new Label();
            lblFilterStatus = new Label();
            lblFilterDate = new Label();
            cmbFilterDoctor = new ComboBox();
            cmbFilterStatus = new ComboBox();
            dtpFilterDate = new DateTimePicker();
            chkFilterDate = new CheckBox();
            btnMainMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // dgvAppointments
            // 
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Location = new Point(30, 79);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(920, 280);
            dgvAppointments.TabIndex = 0;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(30, 21);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(105, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Patient:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(30, 44);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(856, 41);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Location = new Point(30, 386);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(57, 20);
            lblPatient.TabIndex = 4;
            lblPatient.Text = "Patient:";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(471, 383);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(58, 20);
            lblDoctor.TabIndex = 5;
            lblDoctor.Text = "Doctor:";
            // 
            // cmbPatient
            // 
            cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatient.FormattingEnabled = true;
            cmbPatient.Location = new Point(93, 383);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new Size(329, 28);
            cmbPatient.TabIndex = 6;
            // 
            // cmbDoctor
            // 
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(535, 383);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(415, 28);
            cmbDoctor.TabIndex = 7;
            // 
            // lblAppointmentDate
            // 
            lblAppointmentDate.AutoSize = true;
            lblAppointmentDate.Location = new Point(30, 426);
            lblAppointmentDate.Name = "lblAppointmentDate";
            lblAppointmentDate.Size = new Size(136, 20);
            lblAppointmentDate.TabIndex = 8;
            lblAppointmentDate.Text = "Appointment Date:";
            lblAppointmentDate.Click += lblAppointmentDate_Click;
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpAppointmentDate.Format = DateTimePickerFormat.Custom;
            dtpAppointmentDate.Location = new Point(172, 427);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.ShowUpDown = true;
            dtpAppointmentDate.Size = new Size(250, 27);
            dtpAppointmentDate.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(477, 427);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(535, 426);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(415, 28);
            cmbStatus.TabIndex = 11;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(30, 484);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(51, 20);
            lblNotes.TabIndex = 12;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(87, 469);
            txtNotes.MaxLength = 255;
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(863, 55);
            txtNotes.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 559);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(225, 29);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(261, 559);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(225, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(492, 559);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(225, 29);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(723, 559);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(227, 29);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblFilterDoctor
            // 
            lblFilterDoctor.AutoSize = true;
            lblFilterDoctor.Location = new Point(190, 20);
            lblFilterDoctor.Name = "lblFilterDoctor";
            lblFilterDoctor.Size = new Size(58, 20);
            lblFilterDoctor.TabIndex = 18;
            lblFilterDoctor.Text = "Doctor:";
            // 
            // lblFilterStatus
            // 
            lblFilterStatus.AutoSize = true;
            lblFilterStatus.Location = new Point(372, 19);
            lblFilterStatus.Name = "lblFilterStatus";
            lblFilterStatus.Size = new Size(52, 20);
            lblFilterStatus.TabIndex = 19;
            lblFilterStatus.Text = "Status:";
            // 
            // lblFilterDate
            // 
            lblFilterDate.AutoSize = true;
            lblFilterDate.Location = new Point(560, 20);
            lblFilterDate.Name = "lblFilterDate";
            lblFilterDate.Size = new Size(44, 20);
            lblFilterDate.TabIndex = 20;
            lblFilterDate.Text = "Date:";
            // 
            // cmbFilterDoctor
            // 
            cmbFilterDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterDoctor.FormattingEnabled = true;
            cmbFilterDoctor.Location = new Point(190, 43);
            cmbFilterDoctor.Name = "cmbFilterDoctor";
            cmbFilterDoctor.Size = new Size(151, 28);
            cmbFilterDoctor.TabIndex = 21;
            cmbFilterDoctor.SelectedIndexChanged += cmbFilterDoctor_SelectedIndexChanged;
            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Location = new Point(372, 42);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(151, 28);
            cmbFilterStatus.TabIndex = 22;
            cmbFilterStatus.SelectedIndexChanged += cmbFilterStatus_SelectedIndexChanged;
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Format = DateTimePickerFormat.Short;
            dtpFilterDate.Location = new Point(560, 43);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(120, 27);
            dtpFilterDate.TabIndex = 23;
            dtpFilterDate.ValueChanged += dtpFilterDate_ValueChanged;
            // 
            // chkFilterDate
            // 
            chkFilterDate.AutoSize = true;
            chkFilterDate.Location = new Point(723, 42);
            chkFilterDate.Name = "chkFilterDate";
            chkFilterDate.Size = new Size(118, 24);
            chkFilterDate.TabIndex = 24;
            chkFilterDate.Text = "Filter by date";
            chkFilterDate.UseVisualStyleBackColor = true;
            chkFilterDate.CheckedChanged += chkFilterDate_CheckedChanged;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(856, 6);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(94, 29);
            btnMainMenu.TabIndex = 25;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 603);
            Controls.Add(btnMainMenu);
            Controls.Add(chkFilterDate);
            Controls.Add(dtpFilterDate);
            Controls.Add(cmbFilterStatus);
            Controls.Add(cmbFilterDoctor);
            Controls.Add(lblFilterDate);
            Controls.Add(lblFilterStatus);
            Controls.Add(lblFilterDoctor);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpAppointmentDate);
            Controls.Add(lblAppointmentDate);
            Controls.Add(cmbDoctor);
            Controls.Add(cmbPatient);
            Controls.Add(lblDoctor);
            Controls.Add(lblPatient);
            Controls.Add(btnReset);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(dgvAppointments);
            Name = "AppointmentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointments";
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAppointments;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnReset;
        private Label lblPatient;
        private Label lblDoctor;
        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private Label lblAppointmentDate;
        private DateTimePicker dtpAppointmentDate;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblFilterDoctor;
        private Label lblFilterStatus;
        private Label lblFilterDate;
        private ComboBox cmbFilterDoctor;
        private ComboBox cmbFilterStatus;
        private DateTimePicker dtpFilterDate;
        private CheckBox chkFilterDate;
        private Button btnMainMenu;
    }
}