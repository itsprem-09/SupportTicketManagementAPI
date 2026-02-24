using System.ComponentModel.DataAnnotations;

namespace SupportTicketManagementAPI.Models.Dto.User
{
    public class CreateUserDto
    {
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
}
