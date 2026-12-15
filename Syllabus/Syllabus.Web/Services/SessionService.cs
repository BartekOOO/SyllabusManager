using Microsoft.JSInterop;

namespace Syllabus.Web.Services
{
    public sealed class SessionService
    {
        // klucze w localStorage, dzięki temu sesja przeżywa odświeżenie strony
        private const string SessionKey = "syllabus.session";
        private const string EmailKey = "syllabus.email";

        private readonly IJSRuntime _js;

        public SessionService(IJSRuntime js)
        {
            _js = js;
        }

        public string? SessionId { get; private set; }

        public string? Email { get; private set; }

        public bool IsLoggedIn => !string.IsNullOrEmpty(SessionId);

        // layout to nasłuchuje, żeby po wylogowaniu wrócić na logowanie
        public event Action? Changed;

        public async Task LoadAsync()
        {
            SessionId = await _js.InvokeAsync<string?>("localStorage.getItem", SessionKey);
            Email = await _js.InvokeAsync<string?>("localStorage.getItem", EmailKey);
        }

        public async Task SignInAsync(string sessionId, string email)
        {
            SessionId = sessionId;
            Email = email;

            await _js.InvokeVoidAsync("localStorage.setItem", SessionKey, sessionId);
            await _js.InvokeVoidAsync("localStorage.setItem", EmailKey, email);

            Changed?.Invoke();
        }

        public async Task SignOutAsync()
        {
            SessionId = null;
            Email = null;

            await _js.InvokeVoidAsync("localStorage.removeItem", SessionKey);
            await _js.InvokeVoidAsync("localStorage.removeItem", EmailKey);

            Changed?.Invoke();
        }
    }
}
