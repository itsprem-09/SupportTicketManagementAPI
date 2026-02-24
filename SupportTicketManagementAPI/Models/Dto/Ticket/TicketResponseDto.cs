using SupportTicketManagementAPI.Models.Dto.User;

namespace SupportTicketManagementAPI.Models.Dto.Ticket
{
    public class TicketResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Priority { get; set; }

        public UserResponseDto AssignedTo { get; set; }

        public UserResponseDto CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
