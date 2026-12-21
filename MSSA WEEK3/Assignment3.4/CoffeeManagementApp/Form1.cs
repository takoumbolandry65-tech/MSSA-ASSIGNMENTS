using System.ComponentModel;

namespace CoffeeManagementApp
{
    public partial class Form1 : Form
    {
        BindingList<Coffee> coffees = new BindingList<Coffee>();

        public Form1()
        {
            InitializeComponent();

            cmbSize.Items.AddRange(new string[]
            {
                "Small", "Medium", "Large"
            });

            cmbRoast.Items.AddRange(new string[]
            {
                "Light", "Medium", "Dark"
            });

            cmbCaffeine.Items.AddRange(new string[]
            {
                "Regular", "Decaf"
            });

            cmbSize.SelectedIndex = 0;
            cmbRoast.SelectedIndex = 0;
            cmbCaffeine.SelectedIndex = 0;

            dgvCoffee.DataSource = coffees;

            dgvCoffee.AutoGenerateColumns = true;

            dgvCoffee.ReadOnly = true;
            dgvCoffee.AllowUserToAddRows = false;
            dgvCoffee.MultiSelect = false;

            dgvCoffee.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCoffee.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                !decimal.TryParse(txtPrice.Text, out decimal price) ||
                price < 0)
            {
                MessageBox.Show("Please enter valid information.");
                return;
            }

            Coffee coffee = new Coffee()
            {
                Id = id,
                Name = txtName.Text,
                Size = cmbSize.Text,
                Price = price,
                RoastType = cmbRoast.Text,
                Caffeine = cmbCaffeine.Text
            };

            coffees.Add(coffee);

            MessageBox.Show("Coffee added successfully!");

            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCoffee.CurrentRow?.DataBoundItem is Coffee coffee)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this coffee?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    coffees.Remove(coffee);
                }
            }
            else
            {
                MessageBox.Show("Please select a coffee.");
            }
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();

            cmbSize.SelectedIndex = 0;
            cmbRoast.SelectedIndex = 0;
            cmbCaffeine.SelectedIndex = 0;

            txtId.Focus();
        }
    }
}