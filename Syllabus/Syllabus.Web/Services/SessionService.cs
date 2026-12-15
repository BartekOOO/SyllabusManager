using Microsoft.JSInterop;

namespace Syllabus.Web.Services
{
    /// <summary>Przechowuje sesję zalogowanego użytkownika w pamięci i w localStorage.</summary>
    public sealed class SessionService
    {
        private const string SessionKey = "syllabus.session";
        private const string EmailKey = "syllabus.email";

        private readonly IJSRuntime _js;

        /// <summary>Tworzy serwis sesji.</summary>
        /// <param name="js">Dostęp do JavaScriptu, potrzebny do localStorage.</param>
        public SessionService(IJSRuntime js)
        {
            _js = js;
        }

        /// <summary>Identyfikator sesji wysyłany do API w nagłówku Authorization.</summary>
        public string? SessionId { get; private set; }

        /// <summary>Adres e-mail zalogowanego użytkownika, pokazywany w górnym pasku.</summary>
        public string? Email { get; private set; }

        /// <summary>Informuje, czy ktoś jest zalogowany.</summary>
        public bool IsLoggedIn => !string.IsNullOrEmpty(SessionId);

        /// <summary>Wywoływane po zalogowaniu i wylogowaniu, żeby menu odświeżyło się samo.</summary>
        public event Action? Changed;

        /// <summary>Wczytuje zapisaną sesję przy starcie aplikacji (po odświeżeniu strony).</summary>
        public async Task LoadAsync()
        {
            SessionId = await _js.InvokeAsync<string?>("localStorage.getItem", SessionKey);
            Email = await _js.InvokeAsync<string?>("localStorage.getItem", EmailKey);
        }

        /// <summary>Zapisuje sesję po udanym logowaniu.</summary>
        /// <param name="sessionId">Identyfikator sesji z API.</param>
        /// <param name="email">Adres e-mail użyty do logowania.</param>
        public async Task SignInAsync(string sessionId, string email)
        {
            SessionId = sessionId;
            Email = email;

            await _js.InvokeVoidAsync("localStorage.setItem", SessionKey, sessionId);
            await _js.InvokeVoidAsync("localStorage.setItem", EmailKey, email);

            Changed?.Invoke();
        }

        /// <summary>Usuwa sesję z pamięci i z localStorage.</summary>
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
