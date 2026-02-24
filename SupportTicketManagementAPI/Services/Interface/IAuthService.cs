using Microsoft.AspNetCore.Mvc;
using SupportTicketManagementAPI.Models.Dto.Auth;
using SupportTicketManagementAPI.Models.Dto.User;

namespace SupportTicketManagementAPI.Services.Interface
{
    public interface IAuthService
    {
        public Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
