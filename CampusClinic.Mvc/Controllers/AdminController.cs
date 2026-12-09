using CampusClinic.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampusClinic.Mvc.Models;

namespace CampusClinic.Mvc.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(ClinicApiClient api) : Controller
{
    public async Task<IActionResult> Index() => View(await api.AllBookingsAsync());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Decide(int id, string decision) { await api.DecideAsync(id, decision); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Resources() => View(await api.DoctorsAsync());
    [HttpGet] public IActionResult CreateResource() => View(new DoctorViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateResource(DoctorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.CreateDoctorAsync(model);
        if (!response.IsSuccessStatusCode) { ModelState.AddModelError("", "Could not save provider. Check the fields and try again."); return View(model); }
        return RedirectToAction(nameof(Resources));
    }
    [HttpGet] public async Task<IActionResult> EditResource(int id) => await api.DoctorAsync(id) is { } doctor ? View(doctor) : NotFound();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditResource(int id, DoctorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var response = await api.UpdateDoctorAsync(id, model);
        if (!response.IsSuccessStatusCode) { ModelState.AddModelError("", "Could not update provider."); return View(model); }
        return RedirectToAction(nameof(Resources));
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> DeleteResource(int id) { await api.DeleteDoctorAsync(id); return RedirectToAction(nameof(Resources)); }
}
