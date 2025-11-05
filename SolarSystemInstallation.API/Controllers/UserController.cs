using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SolarSystemInstallation.Domain.Models;
using SolarSystemInstallation.Infrastructure.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SolarSystemInstallation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repo;
        private readonly IConfiguration _config; 

        public UserController(UserRepository repo,IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterUser model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                return BadRequest(new { message = "Username, Email, and Password are required." });
            }

            bool success = _repo.RegisterUser(model);
            if (success)
                return Ok(new { message = "User registered successfully." });
            else
                return StatusCode(500, new { message = "Error registering user." });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserModel model)
        {
            var user = _repo.ValidateUser(model.Username, model.Password);
            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            // ✅ Generate JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            string jwt = tokenHandler.WriteToken(token);

            return Ok(new
            {
                message = "Login successful",
                token = jwt,
                role = user.Role,
                username = user.Username
            });
        }
    }
}
