using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    // Used by Librarians and by the Library Owner (both can suspend and restore member privileges).
    public partial class Member_Management_Page : Form
    {
        private readonly int staffID;
        private readonly string staffRole;

        public Member_Management_Page() : this(0, "Librarian")
        {
        }

        public Member_Management_Page(int staffID, string staffRole)
        {
            InitializeComponent();
            this.staffID = staffID;
            this.staffRole = staffRole;
        }

        private void Member_Management_Page_Load(object sender, EventArgs e)
        {
            LoadMembers(string.Empty);
        }

        private void LoadMembers(string keyword)
        {
            try
            {
                DataTable table = new DatabaseManager().SearchMembers(keyword);
                dgvMembers.DataSource = table;
                dgvMembers.Columns["UserID"].Visible = false;
                dgvMembers.Columns["UniversityID"].HeaderText = "University ID";
                dgvMembers.Columns["AccountStatus"].HeaderText = "Account Status";
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text.Trim());
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow == null)
                return;

            DataGridViewRow row = dgvMembers.CurrentRow;
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            lblAccountStatus.Text = string.Format("University ID: {0}\nAccount status: {1}",
                row.Cells["UniversityID"].Value, row.Cells["AccountStatus"].Value);
        }

        private int? SelectedUserID()
        {
            if (dgvMembers.CurrentRow == null)
                return null;
            return Convert.ToInt32(dgvMembers.CurrentRow.Cells["UserID"].Value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int? userID = SelectedUserID();
            if (!userID.HasValue)
            {
                MessageBox.Show("Please select a member first.");
                return;
            }

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(name) || !Program.IsValidEmail(email))
            {
                MessageBox.Show("Name is required and the email must be valid.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().UpdateMember(userID.Value, name, email);
                MessageBox.Show(result.Message);
                LoadMembers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeSuspension(true);
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            ChangeSuspension(false);
        }

        private void ChangeSuspension(bool suspend)
        {
            int? userID = SelectedUserID();
            if (!userID.HasValue)
            {
                MessageBox.Show("Please select a member first.");
                return;
            }

            if (suspend)
            {
                DialogResult confirm = MessageBox.Show(
                    "Suspend this member's borrowing, renewal and booking privileges?",
                    "Confirm Suspension", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                    return;
            }

            try
            {
                OperationResult result = new DatabaseManager().SetMemberSuspension(userID.Value, suspend);
                MessageBox.Show(result.Message);
                LoadMembers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (staffRole == "Librarian")
                new Librarian_Menu(staffID).Show();
            else
                new Owner_Menu(staffID).Show();
            this.Close();
        }
    }
}
