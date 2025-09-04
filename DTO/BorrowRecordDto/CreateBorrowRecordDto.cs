using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO.BorrowRecordDto
{
    public class CreateBorrowRecordDto
    {
        public DateTime DueDate { get; set; } = DateTime.UtcNow;

       
        public int UserId { get; set; }
       

        public int BookId { get; set; }
    }
}
