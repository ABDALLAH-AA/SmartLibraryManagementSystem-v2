using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Policy_Page : Form
    {
        private readonly int ownerID;

        public Policy_Page() : this(0)
        {
        }

        public Policy_Page(int ownerID)
        {
            InitializeComponent();
            this.ownerID = ownerID;
        }

        private void Policy_Page_Load(object sender, EventArgs e)
        {
            try
            {
                LibraryPolicy policy = new DatabaseManager().GetPolicy();
                numMaxLoans.Value = policy.MaxLoans;
                numLoanPeriod.Value = policy.LoanPeriodDays;
                numFinePerDay.Value = policy.FinePerDay;
                numMaxRenewals.Value = policy.MaxRenewals;
                LoadLibrarians();
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void LoadLibrarians()
        {
            DataTable table = new DatabaseManager().GetLibrarians();
            dgvStaff.DataSource = table;
            dgvStaff.Columns["UserID"].Visible = false;
            dgvStaff.Columns["EmployeeID"].HeaderText = "Employee ID";
        }

        private void btnSavePolicy_Click(object sender, EventArgs e)
        {
            LibraryPolicy policy = new LibraryPolicy
            {
                PolicyID = 1,
                MaxLoans = (int)numMaxLoans.Value,
                LoanPeriodDays = (int)numLoanPeriod.Value,
                FinePerDay = numFinePerDay.Value,
                MaxRenewals = (int)numMaxRenewals.Value
            };

            try
            {
                OperationResult result = new DatabaseManager().UpdateLibraryPolicy(policy);
                MessageBox.Show(result.Message);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnAddLibrarian_Click(object sender, EventArgs e)
        {
            string name = txtStaffName.Text.Trim();
            string email = txtStaffEmail.Text.Trim();
            string password = txtStaffPassword.Text;

            int employeeID;
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password) || !Program.IsValidEmail(email))
            {
                MessageBox.Show("Name, a valid email and a password are required.");
                return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.");
                return;
            }
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out employeeID) || employeeID <= 0)
            {
                MessageBox.Show("Employee ID must be a positive whole number.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().CreateLibrarianAccount(name, email, password, employeeID);
                MessageBox.Show(result.Message);
                if (result.Success)
                {
                    txtStaffName.Clear();
                    txtStaffEmail.Clear();
                    txtStaffPassword.Clear();
                    txtEmployeeID.Clear();
                    LoadLibrarians();
                }
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnRevokeLibrarian_Click(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow == null)
            {
                MessageBox.Show("Please select a librarian first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Revoke this librarian's access? The account will no longer be able to log in.",
                "Confirm Revoke", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int userID = Convert.ToInt32(dgvStaff.CurrentRow.Cells["UserID"].Value);
                OperationResult result = new DatabaseManager().RevokeLibrarianAccess(userID);
                MessageBox.Show(result.Message);
                LoadLibrarians();
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Owner_Menu(ownerID).Show();
            this.Close();
        }
    }
}
