using Library_Management_SystemApi.Models;

namespace Library_Management_SystemApi.DTO
{
    public class UpdateUserDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";

       
    }
}
