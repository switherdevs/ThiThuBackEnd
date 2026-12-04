using GAM106.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Tests;

public sealed class SeedTests
{
    [Fact]
    public async Task Seed_has_expected_counts_and_hashes_passwords()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new AppDbContext(options);
        await SeedData.EnsureSeeded(db);
        Assert.True(await db.Teachers.CountAsync() >= 2);
        Assert.True(await db.Classes.CountAsync() >= 3);
        Assert.True(await db.Students.CountAsync() >= 10);
        Assert.All(await db.Teachers.Select(x => x.PasswordHash).ToListAsync(), hash => Assert.True(BCrypt.Net.BCrypt.Verify("Abc@123", hash)));
        Assert.All(await db.Students.Select(x => x.PasswordHash).ToListAsync(), hash => Assert.True(BCrypt.Net.BCrypt.Verify("Abc@123", hash)));
    }
}
