namespace Library_Management_SystemApi.Models
{
    public class User
    {

        public int Id { get; set; }

        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";

        public List<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
