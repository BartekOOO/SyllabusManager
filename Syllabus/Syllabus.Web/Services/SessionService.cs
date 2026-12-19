using System.Net.Http.Json;
using Syllabus.Web.Enums;
using Microsoft.JSInterop;

namespace Syllabus.Web.Services
{
    public sealed class SessionService
    {
        // klucze w localStorage, dzięki temu sesja przeżywa odświeżenie strony
        private const string SessionKey = "syllabus.session";
        private const string EmailKey = "syllabus.email";

        private readonly IJSRuntime _js;
        private readonly HttpClient _http;
        private readonly SyllabusListState _listState;
        private UserRole? _role;

        public bool CanManage => _role is UserRole.Teacher or UserRole.Administrator;
        public bool IsAdministrator => _role == UserRole.Administrator;

        public SessionService(IJSRuntime js, HttpClient http, SyllabusListState listState)
        {
            _js = js;
            _http = http;
            _listState = listState;
        }

        public string? SessionId { get; private set; }

        public string? Email { get; private set; }

        public bool IsLoggedIn => !string.IsNullOrEmpty(SessionId);

        // layout to nasłuchuje, żeby po wylogowaniu wrócić na logowanie
        public event Action? Changed;

        public async Task LoadAsync()
        {
            var sessionId = await _js.InvokeAsync<string?>("localStorage.getItem", SessionKey);
            if (string.IsNullOrEmpty(sessionId))
                return;

            try
            {
                _role = await GetRoleAsync(sessionId);
            }
            catch (ApiException)
            {
                await SignOutAsync();
                return;
            }
            SessionId = sessionId;
            Email = await _js.InvokeAsync<string?>("localStorage.getItem", EmailKey);
        }

        private async Task<UserRole> GetRoleAsync(string sessionId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/users/role");
            request.Headers.Authorization = new("Session", sessionId);
            try
            {
                using var response = await _http.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<UserRole>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                throw new ApiException(null, "Nie udało się sprawdzić uprawnień. Zaloguj się ponownie.");
            }
        }

        public async Task SignInAsync(string sessionId, string email)
        {
            _role = await GetRoleAsync(sessionId);
            SessionId = sessionId;
            Email = email;

            await _js.InvokeVoidAsync("localStorage.setItem", SessionKey, sessionId);
            await _js.InvokeVoidAsync("localStorage.setItem", EmailKey, email);

            Changed?.Invoke();
        }

        public async Task SignOutAsync()
        {
            _role = null;
            _listState.ClearFilters();
            _listState.Status = SyllabusStatus.Published;
            _listState.Sort = "name";
            SessionId = null;
            Email = null;

            await _js.InvokeVoidAsync("localStorage.removeItem", SessionKey);
            await _js.InvokeVoidAsync("localStorage.removeItem", EmailKey);

            Changed?.Invoke();
        }
    }
}
