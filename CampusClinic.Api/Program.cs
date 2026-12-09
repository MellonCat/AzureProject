using CampusClinic.Api.Data;
using CampusClinic.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using CampusClinic.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenTelemetry;
using System.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);
if (!string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
    builder.UseMicrosoftOpenTelemetry(o => o.Exporters = ExportTarget.AzureMonitor);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("Clinic");
if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("Set ConnectionStrings:Clinic through environment configuration or a secret store.");
builder.Services.AddDbContext<ClinicDbContext>(o => o.UseSqlServer(connectionString));
builder.Services.AddIdentityCore<ClinicUser>(options => { options.Password.RequiredLength = 10; options.Password.RequireDigit = true; options.Password.RequireUppercase = true; })
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<ClinicDbContext>();
builder.Services.AddScoped<BookingService>();
var signingKey = builder.Configuration["Jwt:SigningKey"];
if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32) throw new InvalidOperationException("Set Jwt:SigningKey to at least 32 characters through secret configuration.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false, ValidateAudience = false, ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = ClaimTypes.Role
    };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:5000", "https://localhost:5001")));

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "CampusClinic API" }));
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    if (app.Configuration.GetValue<bool>("Database:ApplyMigrations")) db.Database.Migrate();
    else db.Database.EnsureCreated();
    await SeedData.InitializeAsync(db, scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(), scope.ServiceProvider.GetRequiredService<UserManager<ClinicUser>>(), app.Configuration);
}
app.Run();
