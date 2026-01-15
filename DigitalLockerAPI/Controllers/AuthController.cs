using DigitalLockerAPI.Data;
using DigitalLockerAPI.DTOs;
using DigitalLockerAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DigitalLockerAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == dto.Email && x.Password == dto.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                token = "dummy-jwt-token",
                userId = user.Id,
                email = user.Email
            });
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (_context.Users.Any(x => x.Email == dto.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password // hashing added next step
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Registration successful");
        }

    }
}
