using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookStoreApi.DTO;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly string _key = "ThisIsASuperSecretKeyForJWT1234567890";

    [HttpPost("login")]
    public IActionResult Login([FromBody] Logins login)
    {
        if (login.Username == "admin" && login.Password == "admin")
            return Ok(new { token = GenerateJwtToken(login.Username, "Admin") });

        if (login.Username == "user" && login.Password == "user")
            return Ok(new { token = GenerateJwtToken(login.Username, "User") });

        return Unauthorized();
    }

    private string GenerateJwtToken(string username, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

