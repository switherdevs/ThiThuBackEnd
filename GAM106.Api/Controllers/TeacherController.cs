using System.Security.Claims;
using GAM106.Api.Contracts;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Api.Controllers;
[ApiController, Authorize(Roles = "Teacher"), Route("api/teacher")]
public sealed class TeacherController(AppDbContext db) : ControllerBase
{
    int TeacherId => db.Teachers.Where(x => x.MSGV == User.FindFirstValue(ClaimTypes.NameIdentifier)).Select(x => x.Id).FirstOrDefault();
    [HttpGet("classes")] public async Task<IActionResult> Classes() => Ok(await db.Classes.Where(x => x.TeacherId == TeacherId).Select(x => new ClassResponse(x.Id, x.ClassCode, x.Name)).ToListAsync());
    [HttpPost("classes")] public async Task<IActionResult> CreateClass(ClassRequest r) { if (await db.Classes.AnyAsync(x => x.ClassCode == r.ClassCode)) return Conflict(); var c = new Classroom { ClassCode = r.ClassCode, Name = r.Name, TeacherId = TeacherId }; db.Classes.Add(c); await db.SaveChangesAsync(); return Created($"/api/teacher/classes/{c.Id}", new ClassResponse(c.Id, c.ClassCode, c.Name)); }
    [HttpPut("classes/{id:int}")] public async Task<IActionResult> RenameClass(int id, NameRequest r) { var c = await db.Classes.SingleOrDefaultAsync(x => x.Id == id && x.TeacherId == TeacherId); if (c is null) return NotFound(); c.Name = r.Name; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("classes/{id:int}")] public async Task<IActionResult> DeleteClass(int id) { var c = await db.Classes.Include(x => x.Students).SingleOrDefaultAsync(x => x.Id == id && x.TeacherId == TeacherId); if (c is null) return NotFound(); if (c.Students.Count != 0) return Conflict(new { message = "Class contains students" }); db.Classes.Remove(c); await db.SaveChangesAsync(); return NoContent(); }
    [HttpGet("classes/{classId:int}/students")] public async Task<IActionResult> Students(int classId, [FromQuery] string? search) { if (!await db.Classes.AnyAsync(x => x.Id == classId && x.TeacherId == TeacherId)) return NotFound(); var q = db.Students.Where(x => x.ClassroomId == classId); if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.MSSV.Contains(search) || x.Name.Contains(search)); return Ok(await q.Select(x => new StudentResponse(x.Id, x.MSSV, x.Name, x.DateOfBirth, x.Email, x.ClassroomId)).ToListAsync()); }
    [HttpPost("classes/{classId:int}/students")] public async Task<IActionResult> AddStudent(int classId, StudentRequest r) { if (!await db.Classes.AnyAsync(x => x.Id == classId && x.TeacherId == TeacherId)) return NotFound(); if (await db.Students.AnyAsync(x => x.MSSV == r.MSSV)) return Conflict(); var s = new Student { MSSV = r.MSSV, Name = r.Name, DateOfBirth = r.DateOfBirth, Email = r.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123"), ClassroomId = classId }; db.Students.Add(s); await db.SaveChangesAsync(); return Created($"/api/teacher/students/{s.Id}", new StudentResponse(s.Id, s.MSSV, s.Name, s.DateOfBirth, s.Email, s.ClassroomId)); }
    [HttpPut("students/{id:int}")] public async Task<IActionResult> UpdateStudent(int id, StudentUpdateRequest r) { var s = await db.Students.Include(x => x.Classroom).SingleOrDefaultAsync(x => x.Id == id && x.Classroom.TeacherId == TeacherId); if (s is null) return NotFound(); s.Name = r.Name; s.DateOfBirth = r.DateOfBirth; s.Email = r.Email; await db.SaveChangesAsync(); return NoContent(); }
    [HttpPut("students/{id:int}/transfer")] public async Task<IActionResult> Transfer(int id, TransferRequest r) { var s = await db.Students.Include(x => x.Classroom).SingleOrDefaultAsync(x => x.Id == id && x.Classroom.TeacherId == TeacherId); if (s is null) return NotFound(); if (!await db.Classes.AnyAsync(x => x.Id == r.ClassId && x.TeacherId == TeacherId)) return NotFound(); s.ClassroomId = r.ClassId; await db.SaveChangesAsync(); return NoContent(); }
    [HttpDelete("students/{id:int}")] public async Task<IActionResult> DeleteStudent(int id) { var s = await db.Students.Include(x => x.Classroom).SingleOrDefaultAsync(x => x.Id == id && x.Classroom.TeacherId == TeacherId); if (s is null) return NotFound(); db.Students.Remove(s); await db.SaveChangesAsync(); return NoContent(); }
    [HttpPost("students/{id:int}/reset-password")] public async Task<IActionResult> ResetPassword(int id) { var s = await db.Students.Include(x => x.Classroom).SingleOrDefaultAsync(x => x.Id == id && x.Classroom.TeacherId == TeacherId); if (s is null) return NotFound(); s.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123"); await db.SaveChangesAsync(); return NoContent(); }
}
