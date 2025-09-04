using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO.BorrowRecordDto
{
    public class ResultBorrowRecordDto
    {
        public int Id { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

        public DateTime DueDate { get; set; } = DateTime.UtcNow;

        public DateTime? ReturnDate { get; set; }

        public decimal FineAmount { get; set; } = 0;

        public int UserId { get; set; }
        

        public int BookId { get; set; }
        
    }
}
