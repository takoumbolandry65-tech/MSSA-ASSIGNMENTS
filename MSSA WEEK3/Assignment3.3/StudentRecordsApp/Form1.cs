using System.ComponentModel;

namespace StudentRecordsApp
{
    public partial class Form1 : Form
    {
        BindingList<Student> students =
            new BindingList<Student>();

        public Form1()
        {
            InitializeComponent();

            cmbMonth.DataSource =
                Enum.GetValues(typeof(MonthOfAdmission));

            dgvStudents.DataSource = students;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.MultiSelect = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                !char.TryParse(txtGrade.Text, out char grade))
            {
                MessageBox.Show("Please enter valid information.");
                return;
            }

            Student student = new Student()
            {
                StudId = id,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Address = txtAddress.Text,
                AdmissionMonth = cmbMonth.SelectedItem is MonthOfAdmission month
    ? month
    : MonthOfAdmission.January,
                Grade = char.ToUpper(grade)
            };

            students.Add(student);

            MessageBox.Show("Student added successfully!");

            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Student? student =
                     dgvStudents.CurrentRow.DataBoundItem as Student;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes && student != null)
            {
                students.Remove(student);
            }
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtGrade.Clear();

            cmbMonth.SelectedIndex = 0;
            txtId.Focus();
        }
    }
}