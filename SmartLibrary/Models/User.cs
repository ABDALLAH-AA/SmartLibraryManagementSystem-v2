namespace SmartLibrary
{
    // Base class of the UML inheritance tree: User -> Student / Librarian / LibraryOwner.
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
