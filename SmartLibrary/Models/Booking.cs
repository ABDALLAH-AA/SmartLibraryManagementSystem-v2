using System;

namespace SmartLibrary
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int StudentUserID { get; set; }
        public int ResourceID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; }      // Confirmed or Cancelled
    }
}
