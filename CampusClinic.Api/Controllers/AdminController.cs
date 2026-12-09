using CampusClinic.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusClinic.Api.Models;

namespace CampusClinic.Api.Controllers;

[ApiController, Route("api/admin"), Authorize(Roles = "Admin")]
public sealed class AdminController(ClinicDbContext db) : ControllerBase
{
    [HttpPost("resources")]
    public async Task<IActionResult> CreateResource(Doctor doctor)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        doctor.Id = 0; db.Doctors.Add(doctor); await db.SaveChangesAsync();
        return Created($"/api/resources/{doctor.Id}", doctor);
    }

    [HttpPut("resources/{id:int}")]
    public async Task<IActionResult> UpdateResource(int id, Doctor input)
    {
        if (id != input.Id) return BadRequest(new { message = "Route id and body id must match." });
        var doctor = await db.Doctors.FindAsync(id); if (doctor is null) return NotFound();
        doctor.Name = input.Name; doctor.Specialty = input.Specialty; doctor.Location = input.Location; doctor.IsActive = input.IsActive;
        await db.SaveChangesAsync(); return Ok(doctor);
    }

    [HttpDelete("resources/{id:int}")]
    public async Task<IActionResult> DeleteResource(int id)
    {
        var doctor = await db.Doctors.FindAsync(id); if (doctor is null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.DoctorId == id)) return Conflict(new { message = "This provider has appointments; deactivate it instead." });
        db.Doctors.Remove(doctor); await db.SaveChangesAsync(); return NoContent();
    }

    [HttpGet("bookings")]
    public async Task<IActionResult> Bookings() => Ok(await db.Appointments.Include(a => a.Doctor).OrderBy(a => a.StartsAt).ToListAsync());

    [HttpPost("bookings/{id:int}/{decision}")]
    public async Task<IActionResult> Decide(int id, string decision)
    {
        var item = await db.Appointments.FindAsync(id);
        if (item is null) return NotFound();
        if (item.Status != "Pending") return Conflict(new { message = "Only pending appointments can be reviewed." });
        if (decision is not ("approve" or "reject")) return BadRequest(new { message = "Decision must be approve or reject." });
        if (decision == "approve" && await db.Appointments.AnyAsync(a => a.Id != id && a.DoctorId == item.DoctorId && a.Status == "Approved" && a.StartsAt < item.EndsAt && item.StartsAt < a.EndsAt))
            return Conflict(new { message = "An approved appointment already overlaps this time." });
        item.Status = decision == "approve" ? "Approved" : "Rejected";
        await db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> Calendar([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var start = from ?? DateTime.Today;
        var end = to ?? start.AddDays(30);
        return Ok(await db.Appointments.Include(a => a.Doctor).Where(a => a.StartsAt >= start && a.StartsAt < end).OrderBy(a => a.StartsAt).ToListAsync());
    }
}
