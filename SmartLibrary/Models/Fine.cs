using System;

namespace SmartLibrary
{
    public class Fine
    {
        public int FineID { get; set; }
        public int LoanID { get; set; }
        public int StudentUserID { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime FineDate { get; set; }

        // UML: Fine.calculateFine(). Charges finePerDay for every day returned after the due date.
        public static decimal CalculateFine(DateTime dueDate, DateTime returnDate, decimal finePerDay)
        {
            int daysLate = (returnDate.Date - dueDate.Date).Days;
            return daysLate > 0 ? daysLate * finePerDay : 0m;
        }
    }
}
