using SupportTicketManagementAPI.Models.Dto.User;

namespace SupportTicketManagementAPI.Models.Dto.Comment
{
    public class CommentResponseDto
    {
        public int Id { get; set; }

        public string Comment { get; set; }

       public UserResponseDto User { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
