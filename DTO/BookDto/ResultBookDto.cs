using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO.BookDto
{
    public class ResultBookDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public int PublishedYear { get; set; }

        public string Genre { get; set; } = "";

        public int CopiesAvailable { get; set; }
        public int AuthorId { get; set; }
        

        public List<ResultBookBorrowRecordDto> BorrowRecords { get; set; } = new List<ResultBookBorrowRecordDto>();
    }
}
