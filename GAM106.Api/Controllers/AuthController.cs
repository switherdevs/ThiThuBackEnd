using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GAM106.Api.Contracts;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GAM106.Api.Controllers;
[ApiController, Route("api/auth")]
public sealed class AuthController(AppDbContext db, IConfiguration config) : ControllerBase
{
    [AllowAnonymous, HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var teacher = await db.Teachers.SingleOrDefaultAsync(x => x.MSGV == request.Identifier);
        var role = teacher is not null ? "Teacher" : "Student";
        var identifier = teacher?.MSGV ?? request.Identifier;
        var name = teacher?.Name;
        var hash = teacher?.PasswordHash;
        if (teacher is null) { var student = await db.Students.SingleOrDefaultAsync(x => x.MSSV == request.Identifier); hash = student?.PasswordHash; name = student?.Name; }
        if (hash is null || !BCrypt.Net.BCrypt.Verify(request.Password, hash)) return Unauthorized(new { message = "Invalid credentials" });
        var key = config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_KEY")!;
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, identifier), new Claim(ClaimTypes.Name, name!), new Claim(ClaimTypes.Role, role) };
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken("GAM106", "GAM106", claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: creds);
        return Ok(new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), role));
    }
    [Authorize, HttpPost("logout")] public IActionResult Logout() => NoContent();
}
