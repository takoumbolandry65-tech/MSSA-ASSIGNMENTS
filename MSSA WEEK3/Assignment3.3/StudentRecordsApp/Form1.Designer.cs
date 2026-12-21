namespace StudentRecordsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblId = new Label();
            txtId = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblMonth = new Label();
            cmbMonth = new ComboBox();
            lblGrade = new Label();
            txtGrade = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dgvStudents = new DataGridView();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(98, 21);
            lblId.Name = "lblId";
            lblId.Size = new Size(96, 25);
            lblId.TabIndex = 0;
            lblId.Text = "Student ID";
            // 
            // txtId
            // 
            txtId.Location = new Point(12, 59);
            txtId.Name = "txtId";
            txtId.Size = new Size(281, 31);
            txtId.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(98, 93);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(12, 130);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(281, 31);
            txtLastName.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(515, 93);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 4;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(436, 130);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(258, 31);
            txtAddress.TabIndex = 5;
            // 
            // lblMonth
            // 
            lblMonth.AutoSize = true;
            lblMonth.Location = new Point(73, 164);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(154, 25);
            lblMonth.TabIndex = 6;
            lblMonth.Text = "\tAdmission Month";
            // 
            // cmbMonth
            // 
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Location = new Point(12, 204);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(296, 33);
            cmbMonth.TabIndex = 7;
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(515, 181);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(59, 25);
            lblGrade.TabIndex = 8;
            lblGrade.Text = "Grade";
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(436, 209);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(258, 31);
            txtGrade.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(26, 243);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(225, 65);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(436, 251);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(271, 57);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete Student";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(60, 314);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(634, 113);
            dgvStudents.TabIndex = 12;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(515, 21);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 13;
            lblFirstName.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(436, 49);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(258, 31);
            txtFirstName.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(dgvStudents);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtGrade);
            Controls.Add(lblGrade);
            Controls.Add(cmbMonth);
            Controls.Add(lblMonth);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox txtId;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblMonth;
        private ComboBox cmbMonth;
        private Label lblGrade;
        private TextBox txtGrade;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dgvStudents;
        private Label lblFirstName;
        private TextBox txtFirstName;
    }
}
