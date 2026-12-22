using System;

namespace SmartLibrary
{
    public class Report
    {
        public int ReportID { get; set; }
        public int OwnerID { get; set; }
        public string ReportType { get; set; }
        public DateTime GeneratedDate { get; set; }
    }
}
