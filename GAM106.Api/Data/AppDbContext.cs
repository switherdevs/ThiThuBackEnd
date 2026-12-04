using Microsoft.EntityFrameworkCore;

namespace GAM106.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Classroom> Classes => Set<Classroom>();
    public DbSet<Student> Students => Set<Student>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Teacher>().HasIndex(x => x.MSGV).IsUnique();
        b.Entity<Classroom>().HasIndex(x => x.ClassCode).IsUnique();
        b.Entity<Student>().HasIndex(x => x.MSSV).IsUnique();
        b.Entity<Teacher>().Property(x => x.MSGV).HasMaxLength(30);
        b.Entity<Student>().Property(x => x.MSSV).HasMaxLength(30);
        b.Entity<Classroom>().Property(x => x.ClassCode).HasMaxLength(30);
        b.Entity<Teacher>().HasMany(x => x.Classes).WithOne(x => x.Teacher).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Classroom>().HasMany(x => x.Students).WithOne(x => x.Classroom).HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);
    }
}
