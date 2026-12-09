using CampusClinic.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace CampusClinic.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ClinicDbContext db, RoleManager<IdentityRole> roles, UserManager<ClinicUser> users, IConfiguration configuration)
    {
        foreach (var role in new[] { "Member", "Admin" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var demoPassword = configuration["Identity:DemoPassword"];
        if (string.IsNullOrWhiteSpace(demoPassword)) throw new InvalidOperationException("Set Identity:DemoPassword through local environment configuration or a secret store.");
        await EnsureUser(users, "member@campus.edu", demoPassword, "Member");
        await EnsureUser(users, "admin@campus.edu", demoPassword, "Admin");
        var names = new[]
        {
            "Avery Patel", "Sofia Nguyen", "Marcus Chen", "Olivia Tremblay", "Noah Williams",
            "Amara Okafor", "Liam MacDonald", "Maya Singh", "Ethan Brooks", "Zoe Moreau",
            "Daniel Kim", "Priya Nair", "Lucas Bernard", "Fatima Hassan", "Samuel Clarke",
            "Isabelle Roy", "Mateo Garcia", "Clara Wilson", "Ryan Stewart", "Aisha Ahmed"
        };
        var specialties = new[] { "Family Medicine", "Wellness", "Nursing", "Counselling", "Physiotherapy" };
        var seededDoctors = await db.Doctors.OrderBy(d => d.Id).Take(20).ToListAsync();
        for (var i = 0; i < names.Length; i++)
        {
            if (i < seededDoctors.Count)
            {
                seededDoctors[i].Name = $"Dr. {names[i]}";
                seededDoctors[i].Specialty = specialties[i % specialties.Length];
                seededDoctors[i].Location = $"Clinic Room {i % 8 + 1}";
            }
            else
            {
                db.Doctors.Add(new Doctor { Name = $"Dr. {names[i]}", Specialty = specialties[i % specialties.Length], Location = $"Clinic Room {i % 8 + 1}" });
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task EnsureUser(UserManager<ClinicUser> users, string email, string password, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ClinicUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
    }
}
