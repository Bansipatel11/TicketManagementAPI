using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketManagementAPI.Models;

namespace TicketManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        
            private readonly TicketManagmentContext ticketManagmentContext;
            private readonly IConfiguration _configuration;

            public CommentsController(TicketManagmentContext ticketManagmentContext, IConfiguration configuration)
            {
                this.ticketManagmentContext = ticketManagmentContext;
                _configuration = configuration;
            }
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {
            var ticketExists = await ticketManagmentContext.Tickets
                .AnyAsync(t => t.Id == id);

            if (!ticketExists)
                return NotFound("Ticket not found");

            var comments = await ticketManagmentContext.TicketComments
                .Where(c => c.TicketId == id)
                .Include(c => c.User)
                    .ThenInclude(u => u.Role)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var result = comments.Select(comment => new
            {
                id = comment.Id,
                comment = comment.Comment,
                user = new
                {
                    id = comment.User.Id,
                    name = comment.User.Name,
                    email = comment.User.Email,
                    role = new
                    {
                        id = comment.User.Role.Id,
                        name = comment.User.Role.Name
                    },
                    created_at = comment.User.CreatedAt
                },
                created_at = comment.CreatedAt
            });

            return Ok(result);
        }


        [HttpPost("{id}/comment")]
            public async Task<IActionResult> comment(int id, commentTicketDto dto)
            {

                var ticket = await ticketManagmentContext.Tickets
                .Include(t => t.CreatedByNavigation)
                .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(t => t.Id == id);
                if (ticket == null)
                    return NotFound("Ticket not found");
            
                var userId = int.Parse(User.FindFirst("Id")!.Value);
                
                var comment = new TicketComment
                {
                    TicketId = id,
                    UserId = userId,
                    Comment = dto.Comment,
                    //CreatedAt=DateTime.UtcNow
                };
                ticketManagmentContext.TicketComments.Add(comment);
                await ticketManagmentContext.SaveChangesAsync();

            var user = await ticketManagmentContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);


            return Ok(new
                {
                    id = comment.Id,
                    Comment = comment.Comment,
                    created_by = new
                    {
                        id = user.Id,
                        name = user.Name,
                        email = user.Email,
                        role = new
                        {
                            id = user.Role.Id,
                            name = user.Role.Name
                        },
                        created_at = user.CreatedAt
                    }
                });



            }
            [HttpDelete("{Id}")]
            public async Task<IActionResult> DeleteCustomerById(int Id)
            {
                var comment = await ticketManagmentContext.TicketComments.FindAsync(Id);

                if (comment == null)
                {
                    return NotFound();
                }

                ticketManagmentContext.TicketComments.Remove(comment);
                await ticketManagmentContext.SaveChangesAsync();
                return NoContent();
            }
        }
    }
