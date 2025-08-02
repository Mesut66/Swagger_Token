using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swagger_Token.Dto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Swagger_Token.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {

        private readonly string jwtKey = "your-very-strong-secret-key";

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto login)
        {
            // ⚠️ Replace with your own user validation
            if (login.username != "admin" || login.password != "password")
                return Unauthorized();

            // Create token
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, login.username),
            new Claim(ClaimTypes.Role, "Admin") // Optional
        };

            var signinKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(signinKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "your-app",
                audience: "your-app",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

    }
}
