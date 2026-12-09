using CampusClinic.Api.Data;
using CampusClinic.Api.Models;
using CampusClinic.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusClinic.Api.Controllers;

[ApiController, Route("api/bookings"), Authorize]
public sealed class BookingsController(ClinicDbContext db, BookingService service) : ControllerBase
{
    private string Email => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.Identity?.Name ?? "";

    [HttpGet("mine")]
    public async Task<IActionResult> Mine() => Ok(await db.Appointments.Include(a => a.Doctor).Where(a => a.MemberEmail == Email).OrderByDescending(a => a.StartsAt).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateAppointmentRequest request)
    {
        var (booking, error) = await service.CreateAsync(request, Email);
        return booking is null ? Conflict(new { message = error }) : Created($"/api/bookings/{booking.Id}", booking);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var (success, error) = await service.CancelAsync(id, Email);
        return success ? NoContent() : BadRequest(new { message = error });
    }
}
