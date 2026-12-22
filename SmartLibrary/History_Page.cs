using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class History_Page : Form
    {
        private readonly int studentID;

        public History_Page() : this(0)
        {
        }

        public History_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void History_Page_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable table = new DatabaseManager().GetBorrowingHistory(studentID);
                dgvHistory.DataSource = table;
                dgvHistory.Columns["LoanID"].Visible = false;
                dgvHistory.Columns["BookTitle"].HeaderText = "Book";
                dgvHistory.Columns["BorrowDate"].HeaderText = "Borrow Date";
                dgvHistory.Columns["DueDate"].HeaderText = "Due Date";
                dgvHistory.Columns["ReturnDate"].HeaderText = "Return Date";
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
