using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Registration_Page : Form
    {
        public Registration_Page()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string universityID = txtUniversityID.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(universityID) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("All fields must be filled.");
                return;
            }

            if (!Regex.IsMatch(universityID, @"^\d{6,12}$"))
            {
                MessageBox.Show("University ID must contain 6 to 12 digits.");
                return;
            }

            if (!Program.IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Confirm Password doesn't match Password.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().RegisterStudent(name, email, password, universityID);
                MessageBox.Show(result.Message);
                if (result.Success)
                {
                    new LogIn_Page().Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new LogIn_Page().Show();
            this.Close();
        }
    }
}
