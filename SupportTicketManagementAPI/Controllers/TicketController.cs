using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicketManagementAPI.Data;
using SupportTicketManagementAPI.Models;
using SupportTicketManagementAPI.Models.Dto.Ticket;
using SupportTicketManagementAPI.Models.Dto.User;
using System.Security.Claims;

namespace SupportTicketManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId() => int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        private string GetCurrentUserRole() => User.Claims.First(c => c.Type == ClaimTypes.Role).Value;

        [HttpPost]
        [Route("~/tickets")]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
        {
            // Check if user is manager or user if not return forbidden
            if (GetCurrentUserRole() != "USER" && GetCurrentUserRole() != "MANAGER")
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Description))
            {
                return BadRequest("Title and Description are required.");
            }

            // check if priority is valid value (LOW, MEDIUM, HIGH)
            if (!new[] { "LOW", "MEDIUM", "HIGH" }.Contains(dto.Priority.ToUpper()))
            {
                return BadRequest("Invalid priority value. Allowed values are: LOW, MEDIUM, HIGH.");
            }

            int currentUserId = GetCurrentUserId();

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                Status = "OPEN",
                Priority = dto.Priority,
                CreatedBy = currentUserId,
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var currentUser = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == currentUserId);

            if (currentUser == null)
            {
                return BadRequest("User not found.");
            }

            var res = new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt ?? DateTime.UtcNow,
                CreatedBy = new UserResponseDto
                {
                    Id = currentUser.Id,
                    Name = currentUser.Name,
                    Email = currentUser.Email,
                    Role = currentUser.Role != null ?
                        new Models.Dto.Role.RoleResponseDto { Id = currentUser.Role.Id, Name = currentUser.Role.Name } :
                        null,
                    CreatedAt = currentUser.CreatedAt ?? DateTime.UtcNow
                }, 
            };

            return StatusCode(201, res);
        }

        [HttpGet]
        [Route("~/tickets")]
        public async Task<IActionResult> GetAllTickets()
        {

            var role = GetCurrentUserRole();

            if (role == "MANAGER")
            {
                var res = await _context.Tickets
                              .Include(t => t.CreatedByNavigation)
                              .ThenInclude(u => u.Role)
                              .Include(t => t.AssigendToNavigation)
                              .ThenInclude(u => u.Role)
                              .ToListAsync();

                var dtos = res.Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    CreatedAt = t.CreatedAt ?? DateTime.UtcNow,
                    CreatedBy = new UserResponseDto
                    {
                        Id = t.CreatedByNavigation.Id,
                        Name = t.CreatedByNavigation.Name,
                        Email = t.CreatedByNavigation.Email,
                        Role = t.CreatedByNavigation.Role != null ?
                    new Models.Dto.Role.RoleResponseDto { Id = t.CreatedByNavigation.Role.Id, Name = t.CreatedByNavigation.Role.Name } :
                    null,
                        CreatedAt = t.CreatedByNavigation.CreatedAt ?? DateTime.UtcNow
                    },
                    AssignedTo = t.AssigendToNavigation != null ? new UserResponseDto
                    {
                        Id = t.AssigendToNavigation.Id,
                        Name = t.AssigendToNavigation.Name,
                        Email = t.AssigendToNavigation.Email,
                        Role = t.AssigendToNavigation.Role != null ?
                    new Models.Dto.Role.RoleResponseDto { Id = t.AssigendToNavigation.Role.Id, Name = t.AssigendToNavigation.Role.Name } :
                    null,
                        CreatedAt = t.AssigendToNavigation.CreatedAt ?? DateTime.UtcNow
                    } : null
                }).ToList();

                return Ok(dtos);
            }

            else if (role == "SUPPORT")
            {
                var tickets = await _context.Tickets
                                    .Include(t => t.CreatedByNavigation)
                                    .ThenInclude(u => u.Role)
                                    .Include(t => t.AssigendToNavigation)
                                    .ThenInclude(u => u.Role)
                                    .Where(t => t.AssigendTo == GetCurrentUserId())
                                    .ToListAsync();

                var dtos = tickets.Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    CreatedAt = t.CreatedAt ?? DateTime.UtcNow,
                    CreatedBy = new UserResponseDto
                    {
                        Id = t.CreatedByNavigation.Id,
                        Name = t.CreatedByNavigation.Name,
                        Email = t.CreatedByNavigation.Email,
                        Role = t.CreatedByNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = t.CreatedByNavigation.Role.Id, Name = t.CreatedByNavigation.Role.Name } :
                            null,
                        CreatedAt = t.CreatedByNavigation.CreatedAt ?? DateTime.UtcNow
                    },
                    AssignedTo = t.AssigendToNavigation != null ? new UserResponseDto
                    {
                        Id = t.AssigendToNavigation.Id,
                        Name = t.AssigendToNavigation.Name,
                        Email = t.AssigendToNavigation.Email,
                        Role = t.AssigendToNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = t.AssigendToNavigation.Role.Id, Name = t.AssigendToNavigation.Role.Name } :
                            null,
                        CreatedAt = t.AssigendToNavigation.CreatedAt ?? DateTime.UtcNow
                    } : null
                }).ToList();

                return Ok(dtos);
            }

            else if (role == "USER")
            {
                var tickets = await _context.Tickets
                                    .Include(t => t.CreatedByNavigation)
                                    .ThenInclude(u => u.Role)
                                    .Include(t => t.AssigendToNavigation)
                                    .ThenInclude(u => u.Role)
                                    .Where(t => t.CreatedBy == GetCurrentUserId())
                                    .ToListAsync();

                var dtos = tickets.Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    CreatedAt = t.CreatedAt ?? DateTime.UtcNow,
                    CreatedBy = new UserResponseDto
                    {
                        Id = t.CreatedByNavigation.Id,
                        Name = t.CreatedByNavigation.Name,
                        Email = t.CreatedByNavigation.Email,
                        Role = t.CreatedByNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = t.CreatedByNavigation.Role.Id, Name = t.CreatedByNavigation.Role.Name } :
                            null,
                        CreatedAt = t.CreatedByNavigation.CreatedAt ?? DateTime.UtcNow
                    },
                    AssignedTo = t.AssigendToNavigation != null ? new UserResponseDto
                    {
                        Id = t.AssigendToNavigation.Id,
                        Name = t.AssigendToNavigation.Name,
                        Email = t.AssigendToNavigation.Email,
                        Role = t.AssigendToNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = t.AssigendToNavigation.Role.Id, Name = t.AssigendToNavigation.Role.Name } :
                            null,
                        CreatedAt = t.AssigendToNavigation.CreatedAt ?? DateTime.UtcNow
                    } : null
                }).ToList();

                return Ok(dtos);
            }

            else
            {
                return BadRequest("User role is not valid.");
            }
        }

        // assign ticket to support
        [Authorize(Roles = "MANAGER")]
        [HttpPatch("~/tickets/{id}/assign")]
        public async Task<IActionResult> AssignTicket(int id, AssignTicketDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found.");
            }

            var supportUser = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == dto.UserId && u.Role.Name == "SUPPORT");

            if (supportUser == null)
            {
                return BadRequest("Support user not found or user is not a support role.");
            }
            ticket.AssigendTo = supportUser.Id;

            await _context.SaveChangesAsync();

            var res = new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt ?? DateTime.UtcNow,
                CreatedBy = new UserResponseDto
                {
                    Id = supportUser.Id,
                    Name = supportUser.Name,
                    Email = supportUser.Email,
                    Role = supportUser.Role != null ?
                        new Models.Dto.Role.RoleResponseDto { Id = supportUser.Role.Id, Name = supportUser.Role.Name } :
                        null,
                    CreatedAt = supportUser.CreatedAt ?? DateTime.UtcNow
                },
                AssignedTo = ticket.AssigendToNavigation != null ? new UserResponseDto
                {
                    Id = ticket.AssigendToNavigation.Id,
                    Name = ticket.AssigendToNavigation.Name,
                    Email = ticket.AssigendToNavigation.Email,
                    Role = ticket.AssigendToNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = ticket.AssigendToNavigation.Role.Id, Name = ticket.AssigendToNavigation.Role.Name } :
                            null,
                    CreatedAt = ticket.AssigendToNavigation.CreatedAt ?? DateTime.UtcNow
                } : null
            };

            return Ok(res);

        }


        [HttpPatch]
        [Route("~/tickets/{id}/status")]
        [Authorize(Roles ="MANAGER,SUPPORT")]
        public async Task<IActionResult> UpdateTicketStatus(int id, UpdateTicketStatusDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found.");
            }

            if (GetCurrentUserRole() == "SUPPORT" && ticket.AssigendTo != GetCurrentUserId())
            {
                return Forbid();
            }

            if (!new[] { "OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED" }.Contains(dto.Status.ToUpper()))
            {
                return BadRequest("Invalid status value. Allowed values are: OPEN, IN_PROGRESS, RESOLVED, CLOSED.");
            }
            ticket.Status = dto.Status;
            await _context.SaveChangesAsync();

            var res = new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt ?? DateTime.UtcNow,
                CreatedBy = new UserResponseDto
                {
                    Id = ticket.CreatedByNavigation.Id,
                    Name = ticket.CreatedByNavigation.Name,
                    Email = ticket.CreatedByNavigation.Email,
                    Role = ticket.CreatedByNavigation.Role != null ?
                        new Models.Dto.Role.RoleResponseDto { Id = ticket.CreatedByNavigation.Role.Id, Name = ticket.CreatedByNavigation.Role.Name } :
                        null,
                    CreatedAt = ticket.CreatedByNavigation.CreatedAt ?? DateTime.UtcNow
                },
                AssignedTo = ticket.AssigendToNavigation != null ? new UserResponseDto
                {
                    Id = ticket.AssigendToNavigation.Id,
                    Name = ticket.AssigendToNavigation.Name,
                    Email = ticket.AssigendToNavigation.Email,
                    Role = ticket.AssigendToNavigation.Role != null ?
                            new Models.Dto.Role.RoleResponseDto { Id = ticket.AssigendToNavigation.Role.Id, Name = ticket.AssigendToNavigation.Role.Name } :
                            null,
                    CreatedAt = ticket.AssigendToNavigation.CreatedAt ?? DateTime.UtcNow
                } : null
            };

            return Ok(res);
        }

        [HttpDelete("~/tickets/{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound("Ticket not found.");
            }
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
