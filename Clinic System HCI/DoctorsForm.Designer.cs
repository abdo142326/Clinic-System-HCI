namespace Clinic_System_HCI
{
    partial class DoctorsForm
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
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblFilterDepartment = new Label();
            cmbFilterDepartment = new ComboBox();
            lblMaxFee = new Label();
            nudMaxFee = new NumericUpDown();
            btnReset = new Button();
            dgvDoctors = new DataGridView();
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblFee = new Label();
            nudFee = new NumericUpDown();
            lblDepartment = new Label();
            cmbDepartment = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMaxFee).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFee).BeginInit();
            SuspendLayout();
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 15);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(53, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(260, 27);
            txtSearch.TabIndex = 1;
            // 
            // lblFilterDepartment
            // 
            lblFilterDepartment.AutoSize = true;
            lblFilterDepartment.Location = new Point(300, 15);
            lblFilterDepartment.Name = "lblFilterDepartment";
            lblFilterDepartment.Size = new Size(89, 20);
            lblFilterDepartment.TabIndex = 2;
            lblFilterDepartment.Text = "Department";
            // 
            // cmbFilterDepartment
            // 
            cmbFilterDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterDepartment.Location = new Point(300, 38);
            cmbFilterDepartment.Name = "cmbFilterDepartment";
            cmbFilterDepartment.Size = new Size(230, 28);
            cmbFilterDepartment.TabIndex = 3;
            // 
            // lblMaxFee
            // 
            lblMaxFee.AutoSize = true;
            lblMaxFee.Location = new Point(550, 15);
            lblMaxFee.Name = "lblMaxFee";
            lblMaxFee.Size = new Size(62, 20);
            lblMaxFee.TabIndex = 4;
            lblMaxFee.Text = "Max fee";
            // 
            // nudMaxFee
            // 
            nudMaxFee.Location = new Point(550, 38);
            nudMaxFee.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudMaxFee.Name = "nudMaxFee";
            nudMaxFee.Size = new Size(150, 27);
            nudMaxFee.TabIndex = 5;
            nudMaxFee.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            // 
            // btnReset
            // 
            btnReset.Location = new Point(754, 34);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(110, 35);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // dgvDoctors
            // 
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AllowUserToDeleteRows = false;
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Location = new Point(20, 85);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersWidth = 51;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(844, 300);
            dgvDoctors.TabIndex = 7;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 405);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 8;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 428);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(290, 405);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(50, 20);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(290, 428);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(180, 27);
            txtPhone.TabIndex = 11;
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Location = new Point(490, 405);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(32, 20);
            lblFee.TabIndex = 12;
            lblFee.Text = "Fee";
            // 
            // nudFee
            // 
            nudFee.DecimalPlaces = 2;
            nudFee.Location = new Point(490, 428);
            nudFee.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudFee.Name = "nudFee";
            nudFee.Size = new Size(130, 27);
            nudFee.TabIndex = 13;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(640, 405);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(89, 20);
            lblDepartment.TabIndex = 14;
            lblDepartment.Text = "Department";
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Location = new Point(640, 428);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(224, 28);
            cmbDepartment.TabIndex = 15;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 490);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(207, 35);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(233, 490);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(207, 35);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(446, 490);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(207, 35);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(659, 490);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(207, 35);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // DoctorsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 545);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblFilterDepartment);
            Controls.Add(cmbFilterDepartment);
            Controls.Add(lblMaxFee);
            Controls.Add(nudMaxFee);
            Controls.Add(btnReset);
            Controls.Add(dgvDoctors);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblFee);
            Controls.Add(nudFee);
            Controls.Add(lblDepartment);
            Controls.Add(cmbDepartment);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Name = "DoctorsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Doctors";
            ((System.ComponentModel.ISupportInitialize)nudMaxFee).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFilterDepartment;
        private ComboBox cmbFilterDepartment;
        private Label lblMaxFee;
        private NumericUpDown nudMaxFee;
        private Button btnReset;
        private DataGridView dgvDoctors;
        private Label lblName;
        private TextBox txtName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblFee;
        private NumericUpDown nudFee;
        private Label lblDepartment;
        private ComboBox cmbDepartment;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
    }
}