using System;

namespace SmartLibrary
{
    public class Reservation
    {
        public int ReservationID { get; set; }
        public int StudentUserID { get; set; }
        public int BookID { get; set; }
        public DateTime ReservationDate { get; set; }
        public int QueuePosition { get; set; }
        public string Status { get; set; }   // Waiting, Notified, Fulfilled, Cancelled
    }
}
