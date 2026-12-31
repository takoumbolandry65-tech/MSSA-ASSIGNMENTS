using ArmsRoomManager.Enums;
using ArmsRoomManager.Models;
using ArmsRoomManager.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ArmsRoomManager
{
    public partial class Form1 : Form
    {
        private InventoryManager manager = new InventoryManager();
        private string? selectedAssetId;

        // Constructor
        public Form1()
        {
            InitializeComponent();

            ApplyTheme();
            BuildDashboard();
            PopulateComboBoxes();

            // Connect button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;

            // Connect DataGridView event
            dgvEquipment.CellClick += dgvEquipment_CellClick;
            dgvEquipment.CellFormatting += dgvEquipment_CellFormatting;

            if (!manager.LoadData())
            {
                LoadSampleData();
            }

            RefreshGrid();
            ClearInputs();

            this.FormClosing += Form1_FormClosing;
        }

        // Populate ComboBoxes
        private void PopulateComboBoxes()
        {
            cmbCategory.Items.Add("Training");
            cmbCategory.Items.Add("Protective");

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.SelectedIndex = 0;

            cmbStatus.DataSource =
                Enum.GetValues(typeof(EquipmentStatus));

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Load fictional sample data
        private void LoadSampleData()
        {
            manager.AddEquipment(
                new TrainingEquipment("EQ-001", "Training Kit"));

            manager.AddEquipment(
                new ProtectiveEquipment("EQ-002", "Safety Helmet"));

            manager.AddEquipment(
                new ProtectiveEquipment("EQ-003", "Safety Goggles"));
        }

        // Display equipment in the DataGridView
        private void RefreshGrid()
        {
            dgvEquipment.DataSource = null;
            dgvEquipment.DataSource = manager.GetAllEquipment();

            dgvEquipment.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvEquipment.ReadOnly = true;
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.MultiSelect = false;

            dgvEquipment.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            if (dgvEquipment.Columns.Contains("AssetId"))
            {
                dgvEquipment.Columns["AssetId"].HeaderText = "Asset ID";
            }

            if (dgvEquipment.Columns.Contains("Name"))
            {
                dgvEquipment.Columns["Name"].HeaderText = "Equipment Name";
            }
            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            lblTotal.Text =
                manager.GetTotalEquipment().ToString();

            lblAvailable.Text =
                manager.CountByStatus(
                    EquipmentStatus.Available).ToString();

            lblIssued.Text =
                manager.CountByStatus(
                    EquipmentStatus.Issued).ToString();

            lblMaintenance.Text =
                manager.CountByStatus(
                    EquipmentStatus.Maintenance).ToString();
        }
        private void ApplyTheme()
        {
            // Main form
            this.BackColor = Color.FromArgb(244, 246, 248);
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Application title
            pnlHeader.BackColor = Color.FromArgb(23, 46, 36);

            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);

            lblTitle.Location = new Point(20, 10);

            // Dashboard counters
            lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(35, 62, 50);

            lblAvailable.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblAvailable.ForeColor = Color.SeaGreen;

            lblIssued.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblIssued.ForeColor = Color.DarkOrange;

            lblMaintenance.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblMaintenance.ForeColor = Color.Firebrick;
            dgvEquipment.ColumnHeadersDefaultCellStyle.SelectionBackColor =
    Color.FromArgb(35, 62, 50);

            dgvEquipment.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;
            pnlHeader.Resize += (s, e) =>
    RoundCorners(pnlHeader, 12);

            RoundCorners(pnlHeader, 12);
        }
        private Panel CreateDashboardCard(
            string title, Label valueLabel, Color color)
        {
            Panel card = new Panel();

            card.BackColor = Color.White;
            card.Padding = new Padding(15);
            card.Margin = new Padding(6);
            card.Dock = DockStyle.Fill;

            Label titleLabel = new Label();

            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 11);
            titleLabel.ForeColor = Color.DimGray;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 30;

            valueLabel.AutoSize = false;
            valueLabel.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);

            valueLabel.ForeColor = color;
            valueLabel.BackColor = Color.White;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            valueLabel.Dock = DockStyle.Fill;

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Resize += (s, e) => RoundCorners(card, 12);

            RoundCorners(card, 12);

            return card;
        }
        private void RoundCorners(Control control, int radius)
        {
            if (control.Width < radius * 2 ||
                control.Height < radius * 2)
                return;

            int d = radius * 2;

            using GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, d, d, 180, 90);

            path.AddArc(
                control.Width - d, 0, d, d, 270, 90);

            path.AddArc(
                control.Width - d,
                control.Height - d, d, d, 0, 90);

            path.AddArc(
                0, control.Height - d, d, d, 90, 90);

            path.CloseFigure();

            Region oldRegion = control.Region;

            control.Region = new Region(path);

            oldRegion?.Dispose();
        }
        private void BuildDashboard()
        {
            pnlDashboard.Controls.Clear();

            pnlDashboard.BackColor =
                Color.FromArgb(244, 246, 248);

            pnlDashboard.BorderStyle = BorderStyle.None;

            TableLayoutPanel dashboard =
                new TableLayoutPanel();

            dashboard.Dock = DockStyle.Fill;
            dashboard.ColumnCount = 2;
            dashboard.RowCount = 2;

            dashboard.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            dashboard.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            dashboard.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            dashboard.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            dashboard.Controls.Add(
                CreateDashboardCard(
                    "Total Equipment", lblTotal,
                    Color.FromArgb(35, 62, 50)), 0, 0);

            dashboard.Controls.Add(
                CreateDashboardCard(
                    "Available", lblAvailable,
                    Color.SeaGreen), 1, 0);

            dashboard.Controls.Add(
                CreateDashboardCard(
                    "Issued", lblIssued,
                    Color.DarkOrange), 0, 1);

            dashboard.Controls.Add(
                CreateDashboardCard(
                    "Maintenance", lblMaintenance,
                    Color.Firebrick), 1, 1);

            pnlDashboard.Controls.Add(dashboard);
        

        // Buttons
        StyleButton(btnAdd, Color.SeaGreen);
            StyleButton(btnUpdate, Color.RoyalBlue);
            StyleButton(btnDelete, Color.Firebrick);
            StyleButton(btnClear, Color.SlateGray);
            StyleButton(btnSearch, Color.FromArgb(35, 62, 50));
            StyleButton(btnHistory, Color.FromArgb(35, 62, 50));

            // DataGridView
            dgvEquipment.BackgroundColor = Color.White;
            dgvEquipment.BorderStyle = BorderStyle.None;
            dgvEquipment.GridColor = Color.Gainsboro;

            dgvEquipment.EnableHeadersVisualStyles = false;

            dgvEquipment.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 62, 50);

            dgvEquipment.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvEquipment.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvEquipment.ColumnHeadersHeight = 40;

            dgvEquipment.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvEquipment.DefaultCellStyle.BackColor = Color.White;

            dgvEquipment.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 242);

            dgvEquipment.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(53, 107, 84);

            dgvEquipment.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvEquipment.RowTemplate.Height = 35;
            dgvEquipment.RowHeadersVisible = false;

            dgvEquipment.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
        }
        private void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);

            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
        private void dgvEquipment_CellFormatting(
    object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvEquipment.Columns[e.ColumnIndex].Name != "Status"
                || e.Value == null)
                return;

            switch (e.Value.ToString())
            {
                case "Available":
                    e.CellStyle.ForeColor = Color.SeaGreen;
                    break;

                case "Issued":
                    e.CellStyle.ForeColor = Color.DarkOrange;
                    break;

                case "Maintenance":
                    e.CellStyle.ForeColor = Color.Firebrick;
                    break;
            }

            e.CellStyle.SelectionForeColor = Color.White;
        }
        // Add equipment
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAssetId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please complete all required fields.");
                return;
            }

            Equipment equipment;

            if (cmbCategory.Text == "Training")
            {
                equipment = new TrainingEquipment(
                    txtAssetId.Text.Trim(),
                    txtName.Text.Trim());
            }
            else
            {
                equipment = new ProtectiveEquipment(
                    txtAssetId.Text.Trim(),
                    txtName.Text.Trim());
            }

            equipment.Status =
                (EquipmentStatus)cmbStatus.SelectedItem!;

            if (manager.AddEquipment(equipment))
            {
                RefreshGrid();
                ClearInputs();

                MessageBox.Show("Equipment added successfully.");
            }
            else
            {
                MessageBox.Show("Asset ID already exists.");
            }
        }

        // Update equipment
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAssetId == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter the equipment name.");
                return;
            }

            EquipmentStatus status =
                (EquipmentStatus)cmbStatus.SelectedItem!;

            if (manager.UpdateEquipment(
                selectedAssetId, txtName.Text.Trim(), status))
            {
                RefreshGrid();
                ClearInputs();

                MessageBox.Show("Equipment updated successfully.");
            }
        }

        // Delete equipment
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAssetId == null)
            {
                MessageBox.Show("Please select an equipment record.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (manager.DeleteEquipment(selectedAssetId))
                {
                    RefreshGrid();
                    ClearInputs();

                    MessageBox.Show("Equipment deleted successfully.");
                }
            }
        }

        // Search by Asset ID or equipment name
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            ClearInputs();

            var results = manager.GetAllEquipment()
                .Where(eq =>
                    eq.AssetId.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase) ||
                    eq.Name.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            dgvEquipment.DataSource = null;
            dgvEquipment.DataSource = results;
            dgvEquipment.ClearSelection();
        }

        // Select equipment from DataGridView
        private void dgvEquipment_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvEquipment.Rows[e.RowIndex].DataBoundItem
                is Equipment equipment)
            {
                selectedAssetId = equipment.AssetId;

                txtAssetId.Text = equipment.AssetId;
                txtName.Text = equipment.Name;
                cmbCategory.SelectedItem = equipment.Category;
                cmbStatus.SelectedItem = equipment.Status;

                txtAssetId.ReadOnly = true;
                cmbCategory.Enabled = false;
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        // Clear input fields
        private void ClearInputs()
        {
            selectedAssetId = null;

            txtAssetId.Clear();
            txtName.Clear();

            cmbCategory.SelectedIndex = 0;
            cmbStatus.SelectedItem = EquipmentStatus.Available;

            txtAssetId.ReadOnly = false;
            cmbCategory.Enabled = true;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            dgvEquipment.ClearSelection();
        }

        // Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshGrid();
            ClearInputs();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Form historyForm = new Form();

            historyForm.Text = "Transaction History";
            historyForm.Size = new Size(900, 500);
            historyForm.StartPosition = FormStartPosition.CenterParent;

            DataGridView historyGrid = new DataGridView();

            historyGrid.Dock = DockStyle.Fill;
            historyGrid.ReadOnly = true;
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            historyGrid.DataSource = manager.GetTransactions();

            historyForm.Controls.Add(historyGrid);
            historyForm.ShowDialog();
        }
        private void Form1_FormClosing(
    object sender, FormClosingEventArgs e)
        {
            try
            {
                manager.SaveData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
                e.Cancel = true;
            }
        }
    }
}