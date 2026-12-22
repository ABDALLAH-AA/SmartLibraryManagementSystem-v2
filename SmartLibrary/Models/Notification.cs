using System;

namespace SmartLibrary
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int StudentUserID { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }
    }
}
