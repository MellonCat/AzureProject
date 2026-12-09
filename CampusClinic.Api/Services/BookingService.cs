using CampusClinic.Api.Data;
using CampusClinic.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusClinic.Api.Services;

public sealed class BookingService(ClinicDbContext db, ILogger<BookingService> logger)
{
    public async Task<(Appointment? Booking, string? Error)> CreateAsync(CreateAppointmentRequest request, string memberEmail)
    {
        if (!BookingRules.IsValidWindow(request.StartsAt, request.EndsAt, DateTime.Now))
            return (null, "Choose a future appointment time with an end after the start.");
        if (!BookingRules.IsAllowedDuration(request.StartsAt, request.EndsAt))
            return (null, "Appointments must be 30 or 60 minutes.");
        if (!await db.Doctors.AnyAsync(d => d.Id == request.DoctorId && d.IsActive)) return (null, "Doctor not found.");
        var conflict = await db.Appointments.AnyAsync(a => a.DoctorId == request.DoctorId &&
            (a.Status == "Pending" || a.Status == "Approved") && a.StartsAt < request.EndsAt && request.StartsAt < a.EndsAt);
        if (conflict)
        {
            logger.LogWarning("Booking conflict for doctor {DoctorId} at {StartsAt}", request.DoctorId, request.StartsAt);
            return (null, "That doctor already has a booking during this time.");
        }
        var appointment = new Appointment { DoctorId = request.DoctorId, MemberEmail = memberEmail.Trim(), StartsAt = request.StartsAt, EndsAt = request.EndsAt, Status = "Pending" };
        db.Appointments.Add(appointment);
        try
        {
            await db.SaveChangesAsync();
            logger.LogInformation("Appointment request {AppointmentId} created for doctor {DoctorId}", appointment.Id, appointment.DoctorId);
            return (appointment, null);
        }
        catch (DbUpdateException) { return (null, "That time was just booked. Please choose another slot."); }
    }

    public async Task<(bool Success, string? Error)> CancelAsync(int id, string email)
    {
        var item = await db.Appointments.FindAsync(id);
        if (item is null || !string.Equals(item.MemberEmail, email, StringComparison.OrdinalIgnoreCase)) return (false, "Appointment not found.");
        if (!BookingRules.CanCancel(item.Status, item.StartsAt, DateTime.Now)) return (false, "Appointments can only be cancelled at least 24 hours in advance.");
        if (item.Status is "Cancelled" or "Rejected") return (false, "This appointment is already closed.");
        item.Status = "Cancelled";
        await db.SaveChangesAsync();
        logger.LogInformation("Appointment {AppointmentId} cancelled by its owner", item.Id);
        return (true, null);
    }
}

public static class BookingRules
{
    public static bool IsValidWindow(DateTime start, DateTime end, DateTime now) => start > now && end > start;
    // Fixed half-hour slots make the filtered unique index an atomic concurrency guard.
    public static bool IsAllowedDuration(DateTime start, DateTime end) =>
        (end - start).TotalMinutes == 30 && (start.Minute is 0 or 30) && start.Second == 0;
    public static bool IsBlockingStatus(string status) => status is "Pending" or "Approved";
    public static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd) => aStart < bEnd && bStart < aEnd;
    public static bool CanCancel(string status, DateTime startsAt, DateTime now) =>
        (status is "Pending" or "Approved") && startsAt > now.AddHours(24);
}
