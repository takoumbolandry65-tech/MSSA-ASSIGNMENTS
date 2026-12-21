namespace CoffeeManagementApp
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
            lblName = new Label();
            lblSize = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            cmbSize = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblRoast = new Label();
            cmbRoast = new ComboBox();
            lblCaffeine = new Label();
            cmbCaffeine = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dgvCoffee = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCoffee).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 16);
            lblId.Name = "lblId";
            lblId.Size = new Size(87, 25);
            lblId.TabIndex = 0;
            lblId.Text = "Coffee ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(25, 76);
            lblName.Name = "lblName";
            lblName.Size = new Size(116, 25);
            lblName.TabIndex = 1;
            lblName.Text = "Coffee Name";
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(38, 131);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(43, 25);
            lblSize.TabIndex = 2;
            lblSize.Text = "Size";
            // 
            // txtId
            // 
            txtId.Location = new Point(151, 16);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 31);
            txtId.TabIndex = 3;
            // 
            // txtName
            // 
            txtName.Location = new Point(151, 76);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 4;
            // 
            // cmbSize
            // 
            cmbSize.FormattingEnabled = true;
            cmbSize.Location = new Point(126, 131);
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(175, 33);
            cmbSize.TabIndex = 5;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(38, 183);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(49, 25);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(136, 182);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 31);
            txtPrice.TabIndex = 7;
            // 
            // lblRoast
            // 
            lblRoast.AutoSize = true;
            lblRoast.Location = new Point(25, 224);
            lblRoast.Name = "lblRoast";
            lblRoast.Size = new Size(98, 25);
            lblRoast.TabIndex = 8;
            lblRoast.Text = "Roast Type";
            // 
            // cmbRoast
            // 
            cmbRoast.FormattingEnabled = true;
            cmbRoast.Location = new Point(136, 224);
            cmbRoast.Name = "cmbRoast";
            cmbRoast.Size = new Size(189, 33);
            cmbRoast.TabIndex = 9;
            // 
            // lblCaffeine
            // 
            lblCaffeine.AutoSize = true;
            lblCaffeine.Location = new Point(33, 270);
            lblCaffeine.Name = "lblCaffeine";
            lblCaffeine.Size = new Size(76, 25);
            lblCaffeine.TabIndex = 10;
            lblCaffeine.Text = "Caffeine";
            // 
            // cmbCaffeine
            // 
            cmbCaffeine.FormattingEnabled = true;
            cmbCaffeine.Location = new Point(136, 270);
            cmbCaffeine.Name = "cmbCaffeine";
            cmbCaffeine.Size = new Size(233, 33);
            cmbCaffeine.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(30, 350);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(220, 56);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Coffee";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(344, 350);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(157, 56);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete Coffee";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvCoffee
            // 
            dgvCoffee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCoffee.Location = new Point(428, 32);
            dgvCoffee.Name = "dgvCoffee";
            dgvCoffee.RowHeadersWidth = 62;
            dgvCoffee.Size = new Size(360, 225);
            dgvCoffee.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvCoffee);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(cmbCaffeine);
            Controls.Add(lblCaffeine);
            Controls.Add(cmbRoast);
            Controls.Add(lblRoast);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbSize);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(lblSize);
            Controls.Add(lblName);
            Controls.Add(lblId);
            Name = "Form1";
            Text = "Roast Type";
            ((System.ComponentModel.ISupportInitialize)dgvCoffee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblName;
        private Label lblSize;
        private TextBox txtId;
        private TextBox txtName;
        private ComboBox cmbSize;
        private Label lblPrice;

        private Label lblId;
        private TextBox txtPrice;
        private Label lblRoast;
        private ComboBox cmbRoast;
        private Label lblCaffeine;
        private ComboBox cmbCaffeine;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dgvCoffee;
    }
}
