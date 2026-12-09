using System.ComponentModel.DataAnnotations;

namespace CampusClinic.Mvc.Models;

public sealed class DoctorViewModel { public int Id { get; set; } public string Name { get; set; } = ""; public string Specialty { get; set; } = ""; public string Location { get; set; } = ""; public bool IsActive { get; set; } = true; }
public sealed class AppointmentViewModel { public int Id { get; set; } public int DoctorId { get; set; } public DoctorViewModel? Doctor { get; set; } public string MemberEmail { get; set; } = ""; public DateTime StartsAt { get; set; } public DateTime EndsAt { get; set; } public string Status { get; set; } = ""; }
public sealed class LoginViewModel { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password)] public string Password { get; set; } = ""; }
public sealed class BookViewModel { [Range(1, int.MaxValue)] public int DoctorId { get; set; } [Required] public DateTime StartsAt { get; set; } [Required] public DateTime EndsAt { get; set; } }
