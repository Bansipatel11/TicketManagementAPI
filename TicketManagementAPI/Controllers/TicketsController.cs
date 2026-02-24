using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using TicketManagementAPI.Models;

namespace TicketManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly TicketManagmentContext ticketManagmentContext;
        private readonly IConfiguration _configuration;

        public TicketsController(TicketManagmentContext ticketManagmentContext, IConfiguration configuration)
        {
            this.ticketManagmentContext = ticketManagmentContext;
            _configuration = configuration;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTicket()
        {
            var ticket = await ticketManagmentContext.Tickets
                .Include(t => t.CreatedByNavigation)
                .ThenInclude(u => u.Role)
                .Include(t => t.AssignedToNavigation)
                .ThenInclude(u => u.Role).ToListAsync();
            var result = ticket.Select(
                ticket => new
                {
                    id = ticket!.Id,
                    title = ticket.Title,
                    description = ticket.Description,
                    status = ticket.Status,
                    priority = ticket.Priority,
                    created_by = new
                    {
                        id = ticket.CreatedByNavigation.Id,
                        name = ticket.CreatedByNavigation.Name,
                        email = ticket.CreatedByNavigation.Email,
                        role = new
                        {
                            id = ticket.CreatedByNavigation.Role.Id,
                            name = ticket.CreatedByNavigation.Role.Name
                        }
                    },
                    assigned_to = ticket.AssignedToNavigation == null ? null : new
                    {
                        id = ticket.AssignedToNavigation.Id,
                        name = ticket.AssignedToNavigation.Name,
                        email = ticket.AssignedToNavigation.Email,
                        role = new
                        {
                            id = ticket.AssignedToNavigation.Role.Id,
                            name = ticket.AssignedToNavigation.Role.Name
                        }
                    },
                    created_at = ticket.CreatedAt
                });
            return Ok(result);
        }
        [Authorize(Roles = "MANAGER,ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Create(TicketDto dto)
        {
            var userId = int.Parse(User.FindFirst("Id")!.Value);

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = "OPEN",
                CreatedBy = userId
            };

            
            await ticketManagmentContext.Tickets.AddAsync(ticket);
            await ticketManagmentContext.SaveChangesAsync();

            var result = await ticketManagmentContext.Tickets  
                .Include(t => t.CreatedByNavigation)
                .ThenInclude(u => u.Role)
                .Include(t => t.AssignedToNavigation)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(t => t.Id == ticket.Id);

            return Ok(new
            {
                id = result!.Id,
                title = result.Title,
                description = result.Description,
                status = result.Status,
                priority = result.Priority,
                created_by = new
                {
                    id = result.CreatedByNavigation.Id,
                    name = result.CreatedByNavigation.Name,
                    email = result.CreatedByNavigation.Email,
                    role = new
                    {
                        id = result.CreatedByNavigation.Role.Id,
                        name = result.CreatedByNavigation.Role.Name
                    }
                },
                assigned_to = result.AssignedToNavigation == null ? null : new
                {
                    id = result.AssignedToNavigation.Id,
                    name = result.AssignedToNavigation.Name,
                    email = result.AssignedToNavigation.Email,
                    role = new
                    {
                        id = result.AssignedToNavigation.Role.Id,
                        name = result.AssignedToNavigation.Role.Name
                    }
                },
                created_at = result.CreatedAt
            });


        }
        [Authorize(Roles = "MANAGER,SUPPORT")]
        [HttpPut("{id}/assign")]
        public  async  Task<IActionResult> AssignTicket(int id,AssignTicketDto dto)
        {
            var ticket = await ticketManagmentContext.Tickets
        .Include(t => t.CreatedByNavigation)
            .ThenInclude(u => u.Role)
        .Include(t => t.AssignedToNavigation)
            .ThenInclude(u => u.Role)
        .FirstOrDefaultAsync(t => t.Id == id);


            if (ticket == null)
                return NotFound("Ticket not found");

            var user = await ticketManagmentContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == dto.AssignedTo);

            if (user == null)
                return NotFound("User not found");

            ticket.AssignedTo = user.Id;
            await ticketManagmentContext.SaveChangesAsync();
            await ticketManagmentContext.Entry(ticket)
        .Reference(t => t.AssignedToNavigation)
        .LoadAsync();

            await ticketManagmentContext.Entry(ticket.AssignedToNavigation!)
                .Reference(u => u.Role)
                .LoadAsync();

        return Ok(new
           {
                id = ticket.Id,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.Status,
                priority = ticket.Priority,
                created_by = new
                {
                    id = ticket.CreatedByNavigation.Id,
                    name = ticket.CreatedByNavigation.Name,
                    email = ticket.CreatedByNavigation.Email,
                    role = new
                    {
                        id = ticket.CreatedByNavigation.Role.Id,
                        name = ticket.CreatedByNavigation.Role.Name
                    },
                    created_at = ticket.CreatedByNavigation.CreatedAt
                },
                assigned_to = new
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
                },
                created_at = ticket.CreatedAt
            });



        }
        [Authorize(Roles = "MANAGER,SUPPORT")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, StatusTicketDto dto)
        {
            var ticket = await ticketManagmentContext.Tickets
        .Include(t => t.CreatedByNavigation)
            .ThenInclude(u => u.Role)
        .Include(t => t.AssignedToNavigation)
            .ThenInclude(u => u.Role)
        .FirstOrDefaultAsync(t => t.Id == id);


            if (ticket == null)
                return NotFound("Ticket not found");

            var AllowStatus = new[] { "OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED" };
            ticket.Status = dto.Status.ToUpper();

            await ticketManagmentContext.SaveChangesAsync();


            return Ok(new
            {
                id = ticket.Id,
                title = ticket.Title,
                description = ticket.Description,
                status = ticket.Status,
                priority = ticket.Priority,
                created_by = new
                {
                    id = ticket.CreatedByNavigation.Id,
                    name = ticket.CreatedByNavigation.Name,
                    email = ticket.CreatedByNavigation.Email,
                    role = new
                    {
                        id = ticket.CreatedByNavigation.Role.Id,
                        name = ticket.CreatedByNavigation.Role.Name
                    },
                    created_at = ticket.CreatedByNavigation.CreatedAt
                },
                assigned_to = ticket.AssignedToNavigation == null ? null : new
                {
                    id = ticket.AssignedToNavigation.Id,
                    name = ticket.AssignedToNavigation.Name,
                    email = ticket.AssignedToNavigation.Email,
                    role = new
                    {
                        id = ticket.AssignedToNavigation.Role.Id,
                        name = ticket.AssignedToNavigation.Role.Name
                    },
                    created_at = ticket.AssignedToNavigation.CreatedAt
                },
                created_at = ticket.CreatedAt
            });

        }
        [Authorize(Roles = "MANAGER")]
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteCustomerById(int Id)
        {
            var ticket = await ticketManagmentContext.Tickets.FindAsync(Id);

            if (ticket == null)
            {
                return NotFound();
            }

            ticketManagmentContext.Tickets.Remove(ticket);
            await ticketManagmentContext.SaveChangesAsync();
            return NoContent();
        }
    }
    }
