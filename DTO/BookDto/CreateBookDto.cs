namespace Library_Management_SystemApi.DTO.BookDto
{
    public class CreateBookDto
    {
        public string Title { get; set; } = "";

        public int PublishedYear { get; set; }

        public string Genre { get; set; } = "";

        public int CopiesAvailable { get; set; }
        public int AuthorId { get; set; }
    }
}
