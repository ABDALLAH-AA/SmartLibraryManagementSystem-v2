namespace SmartLibrary
{
    // One physical copy of a book. Each copy has exactly one QR/Barcode (UML: Book 1..1 QRBarcode).
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Shelf { get; set; }
        public string Aisle { get; set; }
        public string Status { get; set; }
        public string BarcodeCode { get; set; }

        public string GetLocation()
        {
            return "Shelf " + Shelf + ", Aisle " + Aisle;
        }

        public void UpdateStatus(string newStatus)
        {
            Status = newStatus;
        }
    }
}
