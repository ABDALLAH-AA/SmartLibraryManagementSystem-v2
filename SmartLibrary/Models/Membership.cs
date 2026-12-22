using System;

namespace SmartLibrary
{
    public class Membership
    {
        public int MembershipID { get; set; }
        public int StudentUserID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Fee { get; set; }

        public bool IsActive()
        {
            return EndDate.Date >= DateTime.Today;
        }
    }
}
