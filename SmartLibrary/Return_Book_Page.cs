using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Return_Book_Page : Form
    {
        private readonly int librarianID;

        public Return_Book_Page() : this(0)
        {
        }

        public Return_Book_Page(int librarianID)
        {
            InitializeComponent();
            this.librarianID = librarianID;
        }

        private void Return_Book_Page_Load(object sender, EventArgs e)
        {
            cmbCondition.Items.Clear();
            cmbCondition.Items.Add("Normal");
            cmbCondition.Items.Add("Damaged");
            cmbCondition.Items.Add("Lost");
            cmbCondition.SelectedIndex = 0;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter or scan a barcode.");
                return;
            }

            try
            {
                DatabaseManager db = new DatabaseManager();
                Loan loan = db.GetActiveLoanByBarcode(code);
                if (loan == null)
                {
                    lblLoanInfo.Text = "No active loan was found for this barcode.";
                    return;
                }

                LibraryPolicy policy = db.GetPolicy();
                DateTime today = DateTime.Today;
                decimal fineIfReturnedToday = Fine.CalculateFine(loan.DueDate, today, policy.FinePerDay);

                lblLoanInfo.Text = string.Format(
                    "Book: {0}\nBorrowed by: {1}\nBorrowed: {2:dd MMM yyyy}   |   Due: {3:dd MMM yyyy}\nDays overdue: {4}   |   Fine if returned today: {5:0.00} EGP",
                    loan.BookTitle, loan.StudentName, loan.BorrowDate, loan.DueDate,
                    loan.OverdueDays(today), fineIfReturnedToday);
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string code = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter or scan a barcode.");
                return;
            }

            try
            {
                string condition = cmbCondition.SelectedItem.ToString();
                OperationResult result = new DatabaseManager().ProcessReturn(librarianID, code, condition);
                lblResult.Text = result.Message;
                if (result.Success)
                {
                    txtBarcode.Clear();
                    lblLoanInfo.Text = string.Empty;
                    cmbCondition.SelectedIndex = 0;
                }
                MessageBox.Show(result.Message, result.Success ? "Return Processed" : "Return Failed");
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Librarian_Menu(librarianID).Show();
            this.Close();
        }
    }
}
