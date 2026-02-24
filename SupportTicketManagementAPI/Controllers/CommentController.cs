using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicketManagementAPI.Data;
using SupportTicketManagementAPI.Models;
using SupportTicketManagementAPI.Models.Dto.Comment;
using SupportTicketManagementAPI.Models.Dto.User;
using System.Security.Claims;

namespace SupportTicketManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId() => int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);


        [HttpPost("~/tickets/{id}/comments")]
        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        public async Task<IActionResult> AddComment(int id, CreateCommentDto dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new { Success = false, Message = "Ticket not found" });
            }

            var userId = GetCurrentUserId();

            if (userId == 0)
            {
                return Unauthorized("Must login to add comment");
            }

            var ticketComment = new TicketComment
            {
                TicketId = id,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow,
                UserId = GetCurrentUserId(),
            };

            _context.TicketComments.Add(ticketComment);
            await _context.SaveChangesAsync();

            var activityLog = new TicketStatusLog
            {
                TicketId = id,
                OldStatus = ticket.Status, 
                NewStauts = ticket.Status,
                ChangedBy = userId,
                ChangedAt = DateTime.UtcNow
            };

            _context.TicketStatusLogs.Add(activityLog);
            await _context.SaveChangesAsync();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == ticketComment.UserId);

            var res = new CommentResponseDto
            {
                Id = ticketComment.Id,
                Comment = ticketComment.Comment,
                CreatedAt = (DateTime)ticketComment.CreatedAt,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = new Models.Dto.Role.RoleResponseDto
                    {
                        Id = user.Role.Id,
                        Name = user.Role.Name,
                    },
                    CreatedAt = (DateTime)user.CreatedAt
                },
            };

            return Ok(res);
        }

        [HttpGet("~/tickets/{id}/comments")]
        [Authorize(Roles = "USER,MANAGER,SUPPORT")]
        public async Task<IActionResult> GetComments(int id)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return NotFound(new { Success = false, Message = "Ticket not found" });
            }
            var comments = await _context.TicketComments
                .Where(c => c.TicketId == id)
                .Include(c => c.User)
                .ThenInclude(u => u.Role)
                .ToListAsync();
            var res = comments.Select(c => new CommentResponseDto
            {
                Id = c.Id,
                Comment = c.Comment,
                CreatedAt = (DateTime)c.CreatedAt,
                User = new UserResponseDto
                {
                    Id = c.User.Id,
                    Name = c.User.Name,
                    Email = c.User.Email,
                    Role = new Models.Dto.Role.RoleResponseDto { Id = c.User.Role.Id, Name = c.User.Role.Name },
                    CreatedAt = (DateTime)c.User.CreatedAt
                },
            }).ToList();

            return Ok(res);
        }

        [HttpPatch("~/comments/{id}")]
        public async Task<IActionResult> EditComment(int id, CreateCommentDto dto)
        {
            var comment = await _context.TicketComments
                .Include(comment => comment.User)
                .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
            {
                return NotFound(new { Success = false, Message = "Comment not found" });
            }

            // manager can edit any comments
            var currentUserRole = User.Claims.First(c => c.Type == ClaimTypes.Role).Value;

            if (currentUserRole == "MANAGER")
            {
                comment.Comment = dto.Comment;
                await _context.SaveChangesAsync();

                var res = new CommentResponseDto
                {
                    Id = comment.Id,
                    Comment = comment.Comment,
                    CreatedAt = (DateTime)comment.CreatedAt,
                    User = new UserResponseDto
                    {
                        Id = comment.User.Id,
                        Name = comment.User.Name,
                        Email = comment.User.Email,
                        Role = new Models.Dto.Role.RoleResponseDto
                        {
                            Id = comment.User.Role.Id,
                            Name = comment.User.Role.Name,
                        },
                        CreatedAt = (DateTime)comment.User.CreatedAt
                    },
                };

                return Ok(res);
            }
            else
            {
                if (comment.UserId != GetCurrentUserId())
                {
                    return Forbid("You can only edit your own comments");
                }

                comment.Comment = dto.Comment;
                await _context.SaveChangesAsync();
                var res = new CommentResponseDto
                {
                    Id = comment.Id,
                    Comment = comment.Comment,
                    CreatedAt = (DateTime)comment.CreatedAt,
                    User = new UserResponseDto
                    {
                        Id = comment.User.Id,
                        Name = comment.User.Name,
                        Email = comment.User.Email,
                        Role = new Models.Dto.Role.RoleResponseDto
                        {
                            Id = comment.User.Role.Id,
                            Name = comment.User.Role.Name,
                        },
                        CreatedAt = (DateTime)comment.User.CreatedAt
                    },
                };

                return Ok(res);

            }     
        }

        [HttpDelete("~/comments/{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
            {
                return NotFound(new { Success = false, Message = "Comment not found" });
            }

            // manager can edit any comments
            var currentUserRole = User.Claims.First(c => c.Type == ClaimTypes.Role).Value;

            if (currentUserRole == "MANAGER")
            {
                _context.TicketComments.Remove(comment);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            else
            {
                if (comment.UserId != GetCurrentUserId())
                {
                    return Forbid("You can only delete your own comments");
                }

                _context.TicketComments.Remove(comment);

                await _context.SaveChangesAsync();

                return NoContent();

            }
        }
    }
}
