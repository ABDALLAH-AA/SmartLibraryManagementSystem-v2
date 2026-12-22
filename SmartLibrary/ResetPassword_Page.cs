using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class ResetPassword_Page : Form
    {
        public ResetPassword_Page()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string universityID = txtUniversityID.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmNewPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(universityID) ||
                string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("All fields must be filled.");
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Confirm password doesn't match the new password.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().ResetPassword(email, universityID, newPassword);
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
