using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KSIA.FormService.Controllers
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

        [HttpPost("token")]
        public IActionResult GenerateToken([FromBody] TokenRequest request)
        {
            try
            {
                // Генерируем токен с правильными claims
                var tokenHandler = new JwtSecurityTokenHandler();

                // Используем ключ из конфигурации или fallback
                var secretKey = _configuration["Auth:SecretKey"] ?? "your-super-secret-key-with-at-least-32-characters";
                var key = Encoding.UTF8.GetBytes(secretKey);

                var issuer = _configuration["Auth:Issuer"] ?? "KSIA";
                var audience = _configuration["Auth:Audience"] ?? "ksia-form-service";

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, request.UserId?.ToString() ?? "1"),
                    new Claim("userId", request.UserId?.ToString() ?? "1"), // Добавляем явно userId
                    new Claim(ClaimTypes.NameIdentifier, request.UserId?.ToString() ?? "1"), // Стандартный claim
                    new Claim(JwtRegisteredClaimNames.UniqueName, request.Username ?? "testuser"),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, request.Username ?? "testuser"),
                    new Claim(ClaimTypes.Role, request.Role ?? "Admin")
                };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(1),
                    Issuer = issuer,
                    Audience = audience,
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new
                {
                    Token = tokenString,
                    ExpiresIn = 3600,
                    TokenType = "Bearer",
                    Issuer = issuer,
                    Audience = audience
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("simple-token")]
        public IActionResult GetSimpleToken()
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("your-super-secret-key-with-at-least-32-characters");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(ClaimTypes.Name, "testuser"),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(JwtRegisteredClaimNames.Sub, "1"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = "KSIA",
                Audience = "ksia-form-service",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new { token = tokenString });
        }

        [HttpPost("debug-token")]
        public IActionResult DebugToken([FromBody] DebugTokenRequest request)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.ReadJwtToken(request.Token);

                return Ok(new
                {
                    Valid = true,
                    Header = token.Header,
                    Payload = token.Payload,
                    Signature = token.RawSignature,
                    Issuer = token.Issuer,
                    Audience = token.Audiences,
                    Expires = token.ValidTo
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, valid = false });
            }
        }
    }

    public class TokenRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; }
        public int? UserId { get; set; }
    }

    public class DebugTokenRequest
    {
        public string Token { get; set; } = string.Empty;
    }
}