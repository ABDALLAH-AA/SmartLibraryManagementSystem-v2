namespace SmartLibrary
{
    public class Resource
    {
        public int ResourceID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }        // StudyRoom or DigitalResource
        public string AccessInfo { get; set; }

        public bool IsDigital()
        {
            return Type == "DigitalResource";
        }
    }
}
