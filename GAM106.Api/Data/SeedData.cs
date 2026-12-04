using Microsoft.EntityFrameworkCore;

namespace GAM106.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeeded(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Teachers.AnyAsync()) return;
        var teachers = new[] { new Teacher { MSGV = "GV001", Name = "Nguyen An", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123") }, new Teacher { MSGV = "GV002", Name = "Tran Binh", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123") } };
        db.Teachers.AddRange(teachers);
        var classes = new[] { new Classroom { ClassCode = "GAM106-A", Name = "GAM106 A", Teacher = teachers[0] }, new Classroom { ClassCode = "GAM106-B", Name = "GAM106 B", Teacher = teachers[0] }, new Classroom { ClassCode = "GAM106-C", Name = "GAM106 C", Teacher = teachers[1] } };
        db.Classes.AddRange(classes);
        for (var i = 1; i <= 12; i++) db.Students.Add(new Student { MSSV = $"SE{i:000}", Name = $"Student {i}", Email = $"se{i:000}@example.edu", DateOfBirth = new DateOnly(2005, 1, 1).AddDays(i), PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123"), Classroom = classes[(i - 1) % 3] });
        await db.SaveChangesAsync();
    }
}
