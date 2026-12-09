using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CampusClinic.Mvc.Models;
using CampusClinic.Mvc.Services;

namespace CampusClinic.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ClinicApiClient _api;

    public HomeController(ILogger<HomeController> logger, ClinicApiClient api)
    {
        _logger = logger;
        _api = api;
    }

    public async Task<IActionResult> Index(string? search, DateTime? date)
    {
        ViewBag.Search = search;
        ViewBag.Date = date?.ToString("yyyy-MM-dd");
        var doctors = await _api.DoctorsAsync(search, date);
        return View(doctors);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
