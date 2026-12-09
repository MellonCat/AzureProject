using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json.Serialization;
using CampusClinic.Mvc.Models;

namespace CampusClinic.Mvc.Services;

public sealed class ClinicApiClient(HttpClient http, IHttpContextAccessor accessor)
{
    private void SetToken()
    {
        var token = accessor.HttpContext?.User.FindFirst("api_token")?.Value;
        http.DefaultRequestHeaders.Authorization = token is null ? null : new AuthenticationHeaderValue("Bearer", token);
    }
    public async Task<List<DoctorViewModel>> DoctorsAsync(string? search = null, DateTime? date = null)
    {
        var parameters = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) parameters.Add("search=" + Uri.EscapeDataString(search));
        if (date is not null) parameters.Add("date=" + date.Value.ToString("yyyy-MM-dd"));
        var url = "api/resources" + (parameters.Count == 0 ? "" : "?" + string.Join("&", parameters));
        return await http.GetFromJsonAsync<List<DoctorViewModel>>(url) ?? [];
    }
    public async Task<DoctorViewModel?> DoctorAsync(int id) => await http.GetFromJsonAsync<DoctorViewModel>($"api/resources/{id}");
    public async Task<HttpResponseMessage> CreateDoctorAsync(DoctorViewModel doctor) { SetToken(); return await http.PostAsJsonAsync("api/admin/resources", doctor); }
    public async Task<HttpResponseMessage> UpdateDoctorAsync(int id, DoctorViewModel doctor) { SetToken(); return await http.PutAsJsonAsync($"api/admin/resources/{id}", doctor); }
    public async Task<HttpResponseMessage> DeleteDoctorAsync(int id) { SetToken(); return await http.DeleteAsync($"api/admin/resources/{id}"); }
    public async Task<List<AppointmentViewModel>> MyBookingsAsync() { SetToken(); return await http.GetFromJsonAsync<List<AppointmentViewModel>>("api/bookings/mine") ?? []; }
    public async Task<HttpResponseMessage> BookAsync(BookViewModel model) { SetToken(); return await http.PostAsJsonAsync("api/bookings", model); }
    public async Task<HttpResponseMessage> CancelAsync(int id) { SetToken(); return await http.DeleteAsync($"api/bookings/{id}"); }
    public async Task<List<AppointmentViewModel>> AllBookingsAsync() { SetToken(); return await http.GetFromJsonAsync<List<AppointmentViewModel>>("api/admin/bookings") ?? []; }
    public async Task<HttpResponseMessage> DecideAsync(int id, string decision) { SetToken(); return await http.PostAsync($"api/admin/bookings/{id}/{decision}", null); }
    public async Task<(string Token, string Role)?> LoginAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("api/auth/token", new { Email = email, Password = password });
        if (!response.IsSuccessStatusCode) return null;
        var item = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return item is null || string.IsNullOrWhiteSpace(item.AccessToken) ? null : (item.AccessToken, item.Role);
    }
    private sealed class LoginResponse
    {
        [JsonPropertyName("access_token")] public string AccessToken { get; set; } = "";
        [JsonPropertyName("role")] public string Role { get; set; } = "Member";
    }
}
