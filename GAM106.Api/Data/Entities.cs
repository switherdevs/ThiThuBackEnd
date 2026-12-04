namespace GAM106.Api.Data;

public sealed class Teacher { public int Id { get; set; } public string MSGV { get; set; } = ""; public string Name { get; set; } = ""; public string PasswordHash { get; set; } = ""; public List<Classroom> Classes { get; set; } = []; }
public sealed class Classroom { public int Id { get; set; } public string ClassCode { get; set; } = ""; public string Name { get; set; } = ""; public int TeacherId { get; set; } public Teacher Teacher { get; set; } = null!; public List<Student> Students { get; set; } = []; }
public sealed class Student { public int Id { get; set; } public string MSSV { get; set; } = ""; public string Name { get; set; } = ""; public DateOnly DateOfBirth { get; set; } public string Email { get; set; } = ""; public string PasswordHash { get; set; } = ""; public int ClassroomId { get; set; } public Classroom Classroom { get; set; } = null!; }
