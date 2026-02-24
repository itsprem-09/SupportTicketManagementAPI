using System.ComponentModel.DataAnnotations;

namespace SupportTicketManagementAPI.Models.Dto.Ticket
{
    public class CreateTicketDto
    {
        [MinLength(5,ErrorMessage ="Min 5 characters required in Title")]
        public string Title { get; set; }
        [MinLength(10, ErrorMessage = "Min 10 characters required in Description")]
        public string Description { get; set; }
        public string Priority { get; set; }
    }
}
