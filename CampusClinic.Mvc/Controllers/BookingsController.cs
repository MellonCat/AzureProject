using CampusClinic.Mvc.Models;
using CampusClinic.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusClinic.Mvc.Controllers;

[Authorize]
public sealed class BookingsController(ClinicApiClient api) : Controller
{
    public async Task<IActionResult> Index() => View(await api.MyBookingsAsync());
    [HttpGet] public async Task<IActionResult> Create(int doctorId) { ViewBag.Doctors = await api.DoctorsAsync(); return View(new BookViewModel { DoctorId = doctorId, StartsAt = DateTime.Today.AddDays(1).AddHours(9), EndsAt = DateTime.Today.AddDays(1).AddHours(9.5) }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookViewModel model)
    {
        if (model.EndsAt <= model.StartsAt) ModelState.AddModelError(nameof(model.EndsAt), "End must be after start.");
        if (!ModelState.IsValid) { ViewBag.Doctors = await api.DoctorsAsync(); return View(model); }
        var result = await api.BookAsync(model);
        if (!result.IsSuccessStatusCode) { ModelState.AddModelError("", "The time may be unavailable. Choose another 30-minute appointment."); ViewBag.Doctors = await api.DoctorsAsync(); return View(model); }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id) { await api.CancelAsync(id); return RedirectToAction(nameof(Index)); }
}
