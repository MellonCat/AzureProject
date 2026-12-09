using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CampusClinic.Api.Models;

public sealed class Doctor
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(80)] public string Specialty { get; set; } = "";
    [StringLength(100)] public string Location { get; set; } = "Student Health Centre";
    public bool IsActive { get; set; } = true;
}

public sealed class ClinicUser : IdentityUser { }

public sealed class Appointment
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    [Required, StringLength(100)] public string MemberEmail { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    [Required, StringLength(20)] public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed record CreateAppointmentRequest(int DoctorId, DateTime StartsAt, DateTime EndsAt);
public sealed record LoginRequest(string Email, string Password);
