using CampusClinic.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using CampusClinic.Api.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CampusClinic.Api.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(IConfiguration config, UserManager<ClinicUser> users) : ControllerBase
{
    [HttpPost("token")]
    public async Task<IActionResult> Token(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !await users.CheckPasswordAsync(user, request.Password)) return Unauthorized(new { message = "Invalid email or password." });
        var roles = await users.GetRolesAsync(user);
        var key = config["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("JWT signing key is not configured.");
        var claims = new List<Claim> { new(ClaimTypes.Name, user.Email!), new(ClaimTypes.Email, user.Email!) };
        claims.AddRange(roles.Select(role => new Claim("role", role)));
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: credentials);
        return Ok(new { access_token = new JwtSecurityTokenHandler().WriteToken(token), token_type = "Bearer", expires_in = 7200, role = roles.FirstOrDefault() ?? "Member" });
    }
}
