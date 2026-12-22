using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Membership_Page : Form
    {
        private readonly int studentID;

        public Membership_Page() : this(0)
        {
        }

        public Membership_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void Membership_Page_Load(object sender, EventArgs e)
        {
            LoadMembership();
        }

        private void LoadMembership()
        {
            try
            {
                Membership membership = new DatabaseManager().GetMembership(studentID);
                if (membership == null)
                {
                    lblInfo.Text = "No membership record was found for this account.";
                    return;
                }

                lblInfo.Text = string.Format(
                    "Status: {0}\nStart date: {1:dd MMM yyyy}\nExpiry date: {2:dd MMM yyyy}\nRenewal fee: {3:0.00} EGP per year",
                    membership.IsActive() ? "Active" : "EXPIRED",
                    membership.StartDate, membership.EndDate, DatabaseManager.MembershipFee);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                string.Format("Simulate a payment of {0:0.00} EGP to renew your membership for one year?", DatabaseManager.MembershipFee),
                "Confirm Renewal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                OperationResult result = new DatabaseManager().RenewMembership(studentID);
                MessageBox.Show(result.Message, result.Success ? "Renewal Confirmed" : "Renewal Failed");
                LoadMembership();
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Student_Menu(studentID).Show();
            this.Close();
        }
    }
}
