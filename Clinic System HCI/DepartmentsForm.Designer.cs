namespace Clinic_System_HCI
{
    partial class DepartmentsForm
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
            lblName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnReset = new Button();
            dgvDepartments = new DataGridView();
            SuspendLayout();
            lblName.Location = new Point(20, 335);
            lblName.Name = "lblName";
            lblName.Size = new Size(110, 24);
            lblName.TabIndex = 4;
            lblName.Text = "Name";
            txtName.Location = new Point(20, 360);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 27);
            txtName.TabIndex = 5;
            btnAdd.Location = new Point(20, 400);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 36);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnUpdate.Location = new Point(130, 400);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 36);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnDelete.Location = new Point(240, 400);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnClear.Location = new Point(350, 400);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 36);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            lblSearch.Location = new Point(20, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(110, 24);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search";
            txtSearch.Location = new Point(20, 38);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 1;
            btnReset.Location = new Point(290, 34);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 36);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            dgvDepartments.Location = new Point(20, 85);
            dgvDepartments.Name = "dgvDepartments";
            dgvDepartments.Size = new Size(760, 235);
            dgvDepartments.TabIndex = 3;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnReset);
            Controls.Add(dgvDepartments);
            Name = "DepartmentsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Departments";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnReset;
        private DataGridView dgvDepartments;
    }
}
