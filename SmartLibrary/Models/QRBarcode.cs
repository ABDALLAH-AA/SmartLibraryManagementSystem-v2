namespace SmartLibrary
{
    public class QRBarcode
    {
        public int BarcodeID { get; set; }
        public int BookID { get; set; }
        public string Code { get; set; }

        // Creates a unique, human-readable code for a book copy, e.g. LIB000012.
        public static string GenerateCode(int bookID)
        {
            return "LIB" + bookID.ToString("D6");
        }
    }
}
