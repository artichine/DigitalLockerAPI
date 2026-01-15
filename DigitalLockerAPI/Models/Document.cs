namespace DigitalLockerAPI.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DocumentName { get; set; }
        public string FilePath { get; set; }
        public string Status { get; set; } // Pending, Verified, Rejected
    }
}
