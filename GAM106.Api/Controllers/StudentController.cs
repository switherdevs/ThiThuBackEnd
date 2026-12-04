using System.Security.Claims;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Api.Controllers;
[ApiController, Authorize(Roles = "Student"), Route("api/student")]
public sealed class StudentController(AppDbContext db) : ControllerBase
{
    string MSSV => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet("class")] public async Task<IActionResult> OwnClass() { var s = await db.Students.Where(x => x.MSSV == MSSV).Select(x => new { ClassId = x.Classroom.Id, x.Classroom.ClassCode, ClassName = x.Classroom.Name, Teacher = x.Classroom.Teacher.Name, TeacherMSGV = x.Classroom.Teacher.MSGV }).SingleOrDefaultAsync(); return s is null ? NotFound() : Ok(s); }
    [HttpGet("classmates")] public async Task<IActionResult> Classmates() { var s = await db.Students.Where(x => x.MSSV == MSSV).Select(x => new { x.ClassroomId }).SingleOrDefaultAsync(); if (s is null) return NotFound(); return Ok(await db.Students.Where(x => x.ClassroomId == s.ClassroomId && x.MSSV != MSSV).Select(x => new { x.MSSV, x.Name }).ToListAsync()); }
}
