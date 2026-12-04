using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GAM106.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var key = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_KEY");
if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32) throw new InvalidOperationException("Set Jwt:Key or JWT_KEY to a secret of at least 32 bytes.");
builder.Services.AddDbContext<AppDbContext>(o => { if (builder.Environment.IsEnvironment("Testing")) o.UseInMemoryDatabase("integration-tests"); else o.UseSqlServer(builder.Configuration.GetConnectionString("Default")); });
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => { o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header }); o.AddSecurityRequirement(new OpenApiSecurityRequirement { [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>() }); });
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => { o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = "GAM106", ValidateAudience = true, ValidAudience = "GAM106", ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = ClaimTypes.Role, NameClaimType = ClaimTypes.NameIdentifier }; o.Events = new JwtBearerEvents { OnMessageReceived = context => { if (string.IsNullOrEmpty(context.Token)) context.Token = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>().Get<string>("GAM106.Session:" + context.Request.Cookies["GAM106.Auth"]); return Task.CompletedTask; } }; });
builder.Services.AddAuthorization();
builder.Services.AddMemoryCache();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!app.Environment.IsEnvironment("Testing"))
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Database.SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'[Teachers]') IS NOT NULL AND OBJECT_ID(N'[Classes]') IS NOT NULL AND OBJECT_ID(N'[Students]') IS NOT NULL THEN 1 ELSE 0 END AS [Value]").SingleAsync() == 1)
            await db.Database.ExecuteSqlRawAsync("IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20261204081634_InitialCreate') INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES ('20261204081634_InitialCreate', '10.0.14')");
        await db.Database.MigrateAsync();
    }
    await SeedData.EnsureSeeded(db);
}
app.UseSwagger(); app.UseSwaggerUI(o => o.ConfigObject.PersistAuthorization = false);
app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
app.Run();
public partial class Program;
