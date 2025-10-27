using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DanceStudio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Простая проверка для демонстрации
            if (request.Username == "admin" && request.Password == "admin")
            {
                var token = GenerateJwtToken(request.Username, "Admin");
                return Ok(new { token = token, role = "Admin" });
            }
            else if (request.Username == "student" && request.Password == "student")
            {
                var token = GenerateJwtToken(request.Username, "Student");
                return Ok(new { token = token, role = "Student" });
            }

            return Unauthorized("Неверные учетные данные");
        }

        [HttpPost("login-admin")]
        public IActionResult LoginAdmin()
        {
            var token = GenerateJwtToken("admin", "Admin");
            return Ok(new { token = token, role = "Admin" });
        }

        [HttpPost("login-student")]
        public IActionResult LoginStudent()
        {
            var token = GenerateJwtToken("student", "Student");
            return Ok(new { token = token, role = "Student" });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}





