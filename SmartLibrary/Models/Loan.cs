using System;

namespace SmartLibrary
{
    public class Loan
    {
        public int LoanID { get; set; }
        public int StudentUserID { get; set; }
        public int BookID { get; set; }
        public int? LibrarianUserID { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int RenewCount { get; set; }
        public bool IsOverdue { get; set; }

        // Display fields filled from joined tables.
        public string BookTitle { get; set; }
        public string StudentName { get; set; }
        public string BarcodeCode { get; set; }

        public bool IsActive()
        {
            return ReturnDate == null;
        }

        public int OverdueDays(DateTime today)
        {
            return Math.Max(0, (today.Date - DueDate.Date).Days);
        }
    }
}
