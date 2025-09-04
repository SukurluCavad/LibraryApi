namespace Library_Management_SystemApi.DTO.AuthorDto
{
    public class ResultAuthorBookDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public int PublishedYear { get; set; }

        public string Genre { get; set; } = "";

        public int CopiesAvailable { get; set; }
    }
}
