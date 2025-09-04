using System.Security.Principal;

namespace Library_Management_SystemApi.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        public DateTime BorrowDate { get; set; }=DateTime.UtcNow;

        public DateTime DueDate { get; set; } = DateTime.UtcNow;

        public DateTime?ReturnDate { get; set; }

        public decimal FineAmount { get; set; } = 0;

        public int UserId { get; set; }
        public User?User { get; set; }

        public int BookId { get; set; }
        public Book?Book { get; set; }
    }
}
