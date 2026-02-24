using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicketManagementAPI.Data;
using SupportTicketManagementAPI.Models;
using SupportTicketManagementAPI.Models.Dto.Role;
using SupportTicketManagementAPI.Models.Dto.User;
using System.Security.Claims;

namespace SupportTicketManagementAPI.Controllers
{
    [ApiController]
    [Authorize(Roles = "MANAGER")]
    public class UserController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET the role of user from the claims where it is stored like new Claim(ClaimTypes.Role, user.Role.Name)
        private string GetCurrentUserRole() => User.Claims.First(c => c.Type == ClaimTypes.Role).Value;


        [Route("~/users")]
        [HttpPost]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
            {
                return BadRequest(new { Success = false, Message = "Email already exists" });
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);

            if (role == null)
                return BadRequest(new { Success = false, Message = "Invalid role specified" });
            
            if (GetCurrentUserRole() != "MANAGER")
            {
                return Forbid();
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Password = passwordHash,
                Email = dto.Email,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var response = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = new RoleResponseDto { Id = role.Id, Name = role.Name },
                CreatedAt = user.CreatedAt ?? DateTime.UtcNow
            };

            return StatusCode(201,response);
        }

        [HttpGet]
        [Route("/users")]
        [Authorize("MANAGER")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            var response = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = new RoleResponseDto { Id = u.Role?.Id ?? 0, Name = u.Role?.Name ?? "No Role" },
                CreatedAt = u.CreatedAt ?? DateTime.UtcNow
            }).ToList();
            return Ok(response);
        }
    }
}
