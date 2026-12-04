using System.Security.Claims;
using GAM106.Api.Contracts;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Api.Controllers;
[ApiController, Authorize, Route("api/account")]
public sealed class AccountController(AppDbContext db) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!; var role = User.FindFirstValue(ClaimTypes.Role)!;
        if (role == "Teacher") { var t = await db.Teachers.SingleOrDefaultAsync(x => x.MSGV == id); return t is null ? NotFound() : Ok(new ProfileResponse(t.MSGV, t.Name, role)); }
        var s = await db.Students.SingleOrDefaultAsync(x => x.MSSV == id); return s is null ? NotFound() : Ok(new ProfileResponse(s.MSSV, s.Name, role));
    }
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8) return BadRequest(new { message = "New password must contain at least 8 characters" });
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!; var role = User.FindFirstValue(ClaimTypes.Role)!;
        var hash = role == "Teacher" ? (await db.Teachers.SingleOrDefaultAsync(x => x.MSGV == id))?.PasswordHash : (await db.Students.SingleOrDefaultAsync(x => x.MSSV == id))?.PasswordHash;
        if (hash is null) return NotFound(); if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, hash)) return Unauthorized(new { message = "Current password is incorrect" });
        var newHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        if (role == "Teacher") (await db.Teachers.SingleAsync(x => x.MSGV == id)).PasswordHash = newHash; else (await db.Students.SingleAsync(x => x.MSSV == id)).PasswordHash = newHash;
        await db.SaveChangesAsync(); return NoContent();
    }
}
