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
    public class UserController : ControllerBase
    {
        private readonly TicketManagmentContext ticketManagmentContext;
        private readonly IConfiguration _configuration;

        public UserController(TicketManagmentContext ticketManagmentContext, IConfiguration configuration)
        {
            this.ticketManagmentContext = ticketManagmentContext;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetUser()
        {
            var user = await ticketManagmentContext.Users.Include(u => u.Role).Select(
                u => new
                {
                    id = u.Id,
                    name = u.Name,
                    email = u.Email,
                    role = new
                    {
                        id = u.Role.Id,
                        name = u.Role.Name
                    }
                }).ToListAsync();
            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserDto dto)
        {

            var role = await ticketManagmentContext.Roles
        .FirstOrDefaultAsync(r => r.Name == dto.Role);

            if (role == null)
                return BadRequest("Invalid Role");
            var users =new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = dto.Password,
                    RoleId = role.Id,
                //CreatedAt = DateTime.UtcNow

            };
            await ticketManagmentContext.Users.AddAsync(users);
            await ticketManagmentContext.SaveChangesAsync();
            return Ok(new
            {
                id = users.Id,
                name = users.Name,
                email = users.Email,
                role = new
                {
                    id = role.Id,
                    name = role.Name
                }
                //created_at = users.CreatedAt
            });

        }
    }
}
