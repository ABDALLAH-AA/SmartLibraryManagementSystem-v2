using System;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Borrow_Book_Page : Form
    {
        private readonly int studentID;

        public Borrow_Book_Page() : this(0)
        {
        }

        public Borrow_Book_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string code = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter or scan a barcode.");
                return;
            }

            try
            {
                Book book = new DatabaseManager().GetBookByBarcode(code);
                if (book == null)
                {
                    lblBookInfo.Text = "No book matches this barcode.";
                    return;
                }
                lblBookInfo.Text = string.Format("{0} by {1}\nStatus: {2}   |   {3}",
                    book.Title, book.Author, book.Status, book.GetLocation());
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            string code = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter or scan a barcode.");
                return;
            }

            try
            {
                OperationResult result = new DatabaseManager().BorrowBook(studentID, code);
                MessageBox.Show(result.Message);
                if (result.Success)
                {
                    txtBarcode.Clear();
                    lblBookInfo.Text = string.Empty;
                }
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
