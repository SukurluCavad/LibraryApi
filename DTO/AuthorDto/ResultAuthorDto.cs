using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO.AuthorDto
{
    public class ResultAuthorDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Bio { get; set; } = "";

        public List<ResultAuthorBookDto> Books { get; set; } = new List<ResultAuthorBookDto>();
    }
}
