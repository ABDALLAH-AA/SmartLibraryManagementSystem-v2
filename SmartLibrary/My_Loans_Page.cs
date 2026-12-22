using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class My_Loans_Page : Form
    {
        private readonly int studentID;

        public My_Loans_Page() : this(0)
        {
        }

        public My_Loans_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void My_Loans_Page_Load(object sender, EventArgs e)
        {
            LoadLoans();
        }

        private void LoadLoans()
        {
            try
            {
                DataTable table = new DatabaseManager().GetActiveLoans(studentID);
                dgvLoans.DataSource = table;
                dgvLoans.Columns["LoanID"].Visible = false;
                dgvLoans.Columns["BookID"].Visible = false;
                dgvLoans.Columns["BookTitle"].HeaderText = "Book";
                dgvLoans.Columns["BorrowDate"].HeaderText = "Borrow Date";
                dgvLoans.Columns["DueDate"].HeaderText = "Due Date";
                dgvLoans.Columns["RenewCount"].HeaderText = "Renewals";
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (dgvLoans.CurrentRow == null)
            {
                MessageBox.Show("Please select a loan to renew.");
                return;
            }

            try
            {
                int loanID = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanID"].Value);
                OperationResult result = new DatabaseManager().RenewLoan(studentID, loanID);
                MessageBox.Show(result.Message);
                LoadLoans();
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLoans();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Student_Menu(studentID).Show();
            this.Close();
        }
    }
}
