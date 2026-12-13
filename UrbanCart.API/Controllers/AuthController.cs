using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace UrbanCart.API.Controllers
{
    public record LoginRequest(string Email, string Password);

    public class AuthController(IConfiguration configuration) : ApiBaseController
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { Message = "Email and password are required." });

            var expectedPassword = configuration["Auth:DemoPassword"]
                ?? Environment.GetEnvironmentVariable("URBANCART_DEMO_PASSWORD");
            if (string.IsNullOrWhiteSpace(expectedPassword) || request.Password != expectedPassword)
                return Unauthorized(new { Message = "Invalid credentials." });

            var jwtKey = configuration["Jwt:Key"]
                ?? Environment.GetEnvironmentVariable("URBANCART_JWT_KEY");
            if (string.IsNullOrWhiteSpace(jwtKey))
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "JWT signing key is not configured." });

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, request.Email),
                new Claim(ClaimTypes.Email, request.Email),
                new Claim(ClaimTypes.Name, request.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return Ok(new
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = token.ValidTo
            });
        }
    }
}
