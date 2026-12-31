namespace ArmsRoomManager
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
            lblTitle = new Label();
            lblAssetId = new Label();
            txtAssetId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvEquipment = new DataGridView();
            lblTotal = new Label();
            lblAvailable = new Label();
            lblIssued = new Label();
            lblMaintenance = new Label();
            btnHistory = new Button();
            pnlDashboard = new Panel();
            pnlHeader = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).BeginInit();
            pnlDashboard.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Location = new Point(11, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(177, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ArmsRoom Manager";
            // 
            // lblAssetId
            // 
            lblAssetId.AutoSize = true;
            lblAssetId.Location = new Point(12, 115);
            lblAssetId.Name = "lblAssetId";
            lblAssetId.Size = new Size(78, 25);
            lblAssetId.TabIndex = 1;
            lblAssetId.Text = "Asset ID";
            // 
            // txtAssetId
            // 
            txtAssetId.Location = new Point(12, 160);
            txtAssetId.Name = "txtAssetId";
            txtAssetId.Size = new Size(236, 31);
            txtAssetId.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(357, 115);
            lblName.Name = "lblName";
            lblName.Size = new Size(150, 25);
            lblName.TabIndex = 3;
            lblName.Text = "Equipment Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(357, 159);
            txtName.Name = "txtName";
            txtName.Size = new Size(232, 31);
            txtName.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(12, 208);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 25);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(12, 236);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(236, 33);
            cmbCategory.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(372, 193);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(372, 236);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(182, 33);
            cmbStatus.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(17, 310);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 40);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(123, 310);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 40);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(229, 310);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 40);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(357, 310);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(140, 356);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 31);
            txtSearch.TabIndex = 13;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(17, 356);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvEquipment
            // 
            dgvEquipment.AccessibleRole = AccessibleRole.ScrollBar;
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipment.Location = new Point(12, 397);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.ReadOnly = true;
            dgvEquipment.RowHeadersWidth = 62;
            dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipment.Size = new Size(1392, 279);
            dgvEquipment.TabIndex = 15;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(12, 18);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(378, 48);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "Total Equipment: 0";
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Location = new Point(23, 113);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(102, 25);
            lblAvailable.TabIndex = 17;
            lblAvailable.Text = "Available: 0";
            // 
            // lblIssued
            // 
            lblIssued.AutoSize = true;
            lblIssued.Location = new Point(23, 171);
            lblIssued.Name = "lblIssued";
            lblIssued.Size = new Size(82, 25);
            lblIssued.TabIndex = 18;
            lblIssued.Text = "Issued: 0";
            // 
            // lblMaintenance
            // 
            lblMaintenance.AutoSize = true;
            lblMaintenance.Location = new Point(23, 217);
            lblMaintenance.Name = "lblMaintenance";
            lblMaintenance.Size = new Size(131, 25);
            lblMaintenance.TabIndex = 19;
            lblMaintenance.Text = "Maintenance: 0";
            lblMaintenance.Click += label4_Click;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(805, 341);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(220, 40);
            btnHistory.TabIndex = 20;
            btnHistory.Text = "Transaction History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // pnlDashboard
            // 
            pnlDashboard.BorderStyle = BorderStyle.FixedSingle;
            pnlDashboard.Controls.Add(lblAvailable);
            pnlDashboard.Controls.Add(lblIssued);
            pnlDashboard.Controls.Add(lblMaintenance);
            pnlDashboard.Controls.Add(lblTotal);
            pnlDashboard.Location = new Point(1033, 21);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(350, 273);
            pnlDashboard.TabIndex = 21;
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.DarkGreen;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Location = new Point(6, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(831, 73);
            pnlHeader.TabIndex = 22;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(1496, 687);
            Controls.Add(pnlHeader);
            Controls.Add(pnlDashboard);
            Controls.Add(btnHistory);
            Controls.Add(dgvEquipment);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtAssetId);
            Controls.Add(lblAssetId);
            Name = "Form1";
            Text = "ArmsRoom Manager";
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).EndInit();
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAssetId;
        private TextBox txtAssetId;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvEquipment;
       
        private Label lblTotal;
        private Label lblAvailable;
        private Label lblIssued;
        private Label lblMaintenance;
        private Button btnHistory;
        private Panel pnlDashboard;
        private Panel pnlHeader;
    }
}
