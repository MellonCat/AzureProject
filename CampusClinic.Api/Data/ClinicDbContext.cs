using CampusClinic.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CampusClinic.Api.Data;

public sealed class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : IdentityDbContext<Models.ClinicUser>(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Appointment>().HasIndex(a => new { a.DoctorId, a.StartsAt }).IsUnique()
            .HasFilter("[Status] IN ('Pending','Approved')");
        modelBuilder.Entity<Appointment>().Property(a => a.Status).HasMaxLength(20);
    }
}
