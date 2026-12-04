using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GAM106.Api.Contracts;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace GAM106.Api.Controllers;
[ApiController, Route("api/auth")]
public sealed class AuthController(AppDbContext db, IConfiguration config, IMemoryCache cache) : ControllerBase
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
        Response.Cookies.Delete("auth_token", new CookieOptions { Path = "/" });
        var sessionId = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        cache.Set("GAM106.Session:" + sessionId, new JwtSecurityTokenHandler().WriteToken(token), TimeSpan.FromHours(2));
        Response.Cookies.Append("GAM106.Auth", sessionId, new CookieOptions { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, IsEssential = true, Expires = DateTimeOffset.UtcNow.AddHours(2) });
        return Ok(new { role });
    }
    [Authorize, HttpPost("logout")] public IActionResult Logout() { var sessionId = Request.Cookies["GAM106.Auth"]; if (!string.IsNullOrEmpty(sessionId)) cache.Remove("GAM106.Session:" + sessionId); Response.Cookies.Delete("GAM106.Auth", new CookieOptions { HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict }); Response.Cookies.Delete("auth_token", new CookieOptions { Path = "/" }); return NoContent(); }
}
