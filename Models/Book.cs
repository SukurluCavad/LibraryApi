using Microsoft.AspNetCore.SignalR.Protocol;
using System.Reflection.Metadata.Ecma335;

namespace Library_Management_SystemApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public int PublishedYear { get; set; }

        public string Genre { get; set; } = "";

        public int CopiesAvailable { get; set; }
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        public List<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
