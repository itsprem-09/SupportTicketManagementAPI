using SupportTicketManagementAPI.Models.Dto.Role;
using System.Text.Json.Serialization;

namespace SupportTicketManagementAPI.Models.Dto.User
{
    public class UserResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public RoleResponseDto Role { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
