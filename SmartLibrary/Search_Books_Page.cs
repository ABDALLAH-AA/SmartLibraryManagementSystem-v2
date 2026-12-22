using System;
using System.Data;
using System.Windows.Forms;

namespace SmartLibrary
{
    public partial class Search_Books_Page : Form
    {
        private readonly int studentID;

        public Search_Books_Page() : this(0)
        {
        }

        public Search_Books_Page(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
        }

        private void Search_Books_Page_Load(object sender, EventArgs e)
        {
            LoadBooks(string.Empty);
        }

        private void LoadBooks(string keyword)
        {
            try
            {
                DataTable table = new DatabaseManager().SearchBooks(keyword);
                dgvBooks.DataSource = table;
                dgvBooks.Columns["BookID"].Visible = false;
                dgvBooks.Columns["BarcodeCode"].HeaderText = "Barcode";
                dgvBooks.Columns["ISBN"].HeaderText = "ISBN";
                lblDetails.Text = table.Rows.Count == 0
                    ? "No books match your search."
                    : "Select a copy to see its details. Each row is one physical copy.";
            }
            catch (Exception ex)
            {
                Program.ShowDatabaseError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(txtKeyword.Text.Trim());
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
                return;

            DataGridViewRow row = dgvBooks.CurrentRow;
            lblDetails.Text = string.Format("{0} by {1}  |  ISBN: {2}  |  Status: {3}  |  {4}",
                row.Cells["Title"].Value, row.Cells["Author"].Value, row.Cells["ISBN"].Value,
                row.Cells["Status"].Value, row.Cells["Location"].Value);
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Please select a book copy first.");
                return;
            }

            string status = dgvBooks.CurrentRow.Cells["Status"].Value.ToString();
            if (status != "Borrowed")
            {
                MessageBox.Show("Reservations are only available for borrowed copies. This copy is currently: " + status);
                return;
            }

            try
            {
                int bookID = Convert.ToInt32(dgvBooks.CurrentRow.Cells["BookID"].Value);
                OperationResult result = new DatabaseManager().ReserveBook(studentID, bookID);
                MessageBox.Show(result.Message);
                LoadBooks(txtKeyword.Text.Trim());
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
