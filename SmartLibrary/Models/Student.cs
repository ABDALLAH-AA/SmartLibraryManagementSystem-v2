namespace SmartLibrary
{
    public class Student : User
    {
        public string UniversityID { get; set; }
        public bool IsVerified { get; set; }
        public bool IsSuspended { get; set; }
    }
}
