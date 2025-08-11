using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Dtos;

namespace Server.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    private readonly Dictionary<string, string> _users = new()
    {
        { "user", "123456" },
        { "admin", "123456" },
    };

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        if (
            loginRequest == null
            || string.IsNullOrEmpty(loginRequest.Username)
            || string.IsNullOrEmpty(loginRequest.Password)
        )
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        if (
            !_users.TryGetValue(loginRequest.Username, out var password)
            || password != loginRequest.Password
        )
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var key =
            configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key configuration is missing.");
        var expires = DateTime.UtcNow.AddHours(1);

        var roles = new List<string> { "User" };

        if (loginRequest.Username == "admin")
        {
            roles.Add("Admin");
        }

        var claims = new List<Claim> { new(ClaimTypes.Name, loginRequest.Username) };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expires,
            signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(key)
                ),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256
            )
        );

        var tokenString = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(
            token
        );

        return Ok(new { token = tokenString });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetProfile()
    {
        var user = User.Identity?.Name;
        var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new { Username = user, Roles = roles });
    }
}
