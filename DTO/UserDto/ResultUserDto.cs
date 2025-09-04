using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO
{
    public class ResultUserDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";

        public List<ResultUserBorrowRecordDto> BorrowRecords { get; set; } = new List<ResultUserBorrowRecordDto>();
    }
}
