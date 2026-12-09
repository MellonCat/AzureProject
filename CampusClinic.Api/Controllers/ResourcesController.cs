using CampusClinic.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusClinic.Api.Controllers;

[ApiController, Route("api/resources")]
public sealed class ResourcesController(ClinicDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] string? specialty, [FromQuery] DateTime? date)
    {
        var query = db.Doctors.Where(d => d.IsActive);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(d => d.Name.Contains(search) || d.Specialty.Contains(search));
        if (!string.IsNullOrWhiteSpace(specialty)) query = query.Where(d => d.Specialty == specialty);
        var doctors = await query.OrderBy(d => d.Name).ToListAsync();
        if (date is not null)
        {
            var day = date.Value.Date;
            var booked = await db.Appointments.Where(a => a.StartsAt >= day && a.StartsAt < day.AddDays(1) && (a.Status == "Pending" || a.Status == "Approved"))
                .Select(a => new { a.DoctorId, a.StartsAt }).ToListAsync();
            doctors = doctors.Where(d => Enumerable.Range(9, 8).Select(hour => new DateTime(day.Year, day.Month, day.Day, hour, 0, 0))
                .Concat(Enumerable.Range(9, 8).Select(hour => new DateTime(day.Year, day.Month, day.Day, hour, 30, 0)))
                .Any(slot => !booked.Any(b => b.DoctorId == d.Id && b.StartsAt == slot))).ToList();
        }
        return Ok(doctors);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => await db.Doctors.FindAsync(id) is { } doctor ? Ok(doctor) : NotFound();

    [HttpGet("{id:int}/availability")]
    public async Task<IActionResult> Availability(int id, [FromQuery] DateTime date)
    {
        if (!await db.Doctors.AnyAsync(d => d.Id == id && d.IsActive)) return NotFound();
        var day = date.Date;
        var booked = await db.Appointments.Where(a => a.DoctorId == id && a.StartsAt >= day && a.StartsAt < day.AddDays(1) && (a.Status == "Pending" || a.Status == "Approved"))
            .Select(a => a.StartsAt).ToListAsync();
        var free = Enumerable.Range(9, 8).SelectMany(hour => new[] { new DateTime(day.Year, day.Month, day.Day, hour, 0, 0), new DateTime(day.Year, day.Month, day.Day, hour, 30, 0) })
            .Where(slot => !booked.Contains(slot));
        return Ok(free);
    }
}
