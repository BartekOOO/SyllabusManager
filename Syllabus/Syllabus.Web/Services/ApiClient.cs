using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace Syllabus.Web.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _http;
        private readonly SessionService _session;
        private readonly NavigationManager _navigation;

        public ApiClient(HttpClient http, SessionService session, NavigationManager navigation)
        {
            _http = http;
            _session = session;
            _navigation = navigation;
        }

        public async Task<T?> GetAsync<T>(string url)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Get, url);
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T?> PostAsync<T>(string url, object? body = null)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Post, url, body);
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task PostAsync(string url, object body)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Post, url, body);
        }

        public async Task<string> PostForTextAsync(string url, object body)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Post, url, body);
            string text = await response.Content.ReadAsStringAsync();

            // identyfikator sesji bywa w cudzysłowie
            return text.Trim().Trim('"');
        }

        public async Task<T?> PutAsync<T>(string url, object body)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Put, url, body);
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task DeleteAsync(string url)
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Delete, url);
        }

        private async Task<HttpResponseMessage> SendAsync(
            HttpMethod method, string url, object? body = null)
        {
            using var request = new HttpRequestMessage(method, url);

            if (body is not null)
                request.Content = JsonContent.Create(body, body.GetType());

            // nagłówek: Authorization: Session {identyfikator}
            if (_session.IsLoggedIn)
                request.Headers.Authorization = new AuthenticationHeaderValue("Session", _session.SessionId);

            HttpResponseMessage response;

            try
            {
                response = await _http.SendAsync(request);
            }
            catch (HttpRequestException)
            {
                throw new ApiException(null,
                    "Nie można połączyć się z serwerem. Sprawdź, czy API jest uruchomione.");
            }

            if (response.IsSuccessStatusCode)
                return response;

            string message = await ReadErrorAsync(response);
            HttpStatusCode statusCode = response.StatusCode;
            response.Dispose();

            // po restarcie API sesje znikają, wracamy na logowanie
            if (statusCode == HttpStatusCode.Unauthorized)
            {
                await _session.SignOutAsync();
                _navigation.NavigateTo("login");
            }

            throw new ApiException(statusCode, message);
        }

        // API zwraca błędy w różnych formach (JSON, sam tekst, pusta odpowiedź)
        private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();
            string? message = ExtractMessage(body);

            // zepsute polskie znaki z backendu zastępujemy komunikatem domyślnym
            if (string.IsNullOrWhiteSpace(message) || message.Contains('�'))
                return DefaultMessage(response.StatusCode);

            return message;
        }

        private static string? ExtractMessage(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return null;

            try
            {
                using JsonDocument json = JsonDocument.Parse(body);
                JsonElement root = json.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                    return root.GetString();

                if (root.ValueKind != JsonValueKind.Object)
                    return null;

                if (root.TryGetProperty("message", out JsonElement message) &&
                    message.ValueKind == JsonValueKind.String)
                    return message.GetString();

                if (root.TryGetProperty("errors", out JsonElement errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();

                    foreach (JsonProperty field in errors.EnumerateObject())
                    {
                        if (field.Value.ValueKind != JsonValueKind.Array)
                            continue;

                        foreach (JsonElement item in field.Value.EnumerateArray())
                        {
                            string? text = item.GetString();

                            if (!string.IsNullOrWhiteSpace(text))
                                messages.Add(text);
                        }
                    }

                    return string.Join(" ", messages);
                }

                return null;
            }
            catch (JsonException)
            {
                // zwykły tekst, nie JSON
                return body.Trim();
            }
        }

        private static string DefaultMessage(HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.BadRequest => "Podane dane są nieprawidłowe.",
                HttpStatusCode.Unauthorized => "Sesja wygasła. Zaloguj się ponownie.",
                HttpStatusCode.Forbidden => "Nie masz uprawnień do tej operacji.",
                HttpStatusCode.NotFound => "Nie znaleziono wskazanych danych.",
                HttpStatusCode.Conflict => "Takie dane już istnieją albo są powiązane z innymi danymi.",
                _ => "Operacja nie powiodła się. Spróbuj ponownie."
            };
        }
    }
}
