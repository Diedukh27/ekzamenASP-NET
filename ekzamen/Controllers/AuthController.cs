using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ekzamen.Controllers
{
    // Модель для входу (DTO)
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // 1. Логін і генерація JWT-токена
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Тестова перевірка користувача (замість БД)
            if (request.Username != "admin" || request.Password != "1234")
            {
                return Unauthorized(new { message = "Невірний логін або пароль" });
            }

            // Дані (Claims), які зашиваються в токен
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            // Ключ має збігатися з тим, що в Program.cs!
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("SuperSecretKeyForJwtToken1234567890!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = jwtString });
        }

        // 2. Закритий ендпоінт для перевірки токена
        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            var userName = User.Identity?.Name;
            return Ok(new
            {
                message = $"Привіт, {userName}! Доступ через JWT працює."
            });
        }
    }
}