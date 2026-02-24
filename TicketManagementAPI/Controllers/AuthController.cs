using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketManagementAPI.Models;

namespace TicketManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TicketManagmentContext _ticketManagmentContext;
        private readonly IConfiguration _configuration;

        public AuthController(TicketManagmentContext ticketManagmentContext, IConfiguration configuration)
        {
            _ticketManagmentContext = ticketManagmentContext;
            _configuration = configuration;
        }


        [AllowAnonymous]
        private string GenerateJwtToken(User user) 
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
         new Claim(ClaimTypes.Name, user.Name),
         new Claim("Id", user.Id.ToString()),
         //new Claim(ClaimTypes.Role, user.Role)
     };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous]
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            var user = await _ticketManagmentContext.Users
                    .FirstOrDefaultAsync(u => u.Email == Email && u.Password == Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or Role" });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new { user.Id, user.Name}
            });
        }
    }
}
