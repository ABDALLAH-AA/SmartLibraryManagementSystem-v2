namespace SmartLibrary
{
    // The library keeps exactly one policy row (PolicyID = 1).
    public class LibraryPolicy
    {
        public int PolicyID { get; set; }
        public int MaxLoans { get; set; }
        public int LoanPeriodDays { get; set; }
        public decimal FinePerDay { get; set; }
        public int MaxRenewals { get; set; }
    }
}
