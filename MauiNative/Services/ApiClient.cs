using System.Net.Http.Json;
using System.Text.Json;

namespace ShopMobileMaui.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly AppSettings _settings;
    private readonly AnalyticsService _analytics;
    private static readonly JsonSerializerOptions Opt = new(JsonSerializerDefaults.Web);

    public ApiClient(AppSettings settings, AnalyticsService analytics)
    {
        _settings = settings;
        _analytics = analytics;
        _http = new HttpClient { BaseAddress = new Uri(settings.ApiBaseUrl), Timeout = TimeSpan.FromSeconds(15) };
    }

    public bool IsOnline => _settings.UseApi;

    public async Task<T?> GetAsync<T>(string path)
    {
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                await AttachToken();
                var res = await _http.GetAsync(path);
                if (!res.IsSuccessStatusCode) { _analytics.Track("api_error", path + " " + res.StatusCode); return default; }
                return await res.Content.ReadFromJsonAsync<T>(Opt);
            }
            catch (Exception ex) { _analytics.Track("api_exception", ex.Message); if (attempt == 1) return default; await Task.Delay(400); }
        }
        return default;
    }

    public async Task<T?> SendAsync<T>(string path, HttpMethod method, object body)
    {
        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                await AttachToken();
                var req = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body, options: Opt) };
                var res = await _http.SendAsync(req);
                if (!res.IsSuccessStatusCode) { _analytics.Track("api_error", path + " " + res.StatusCode); return default; }
                return await res.Content.ReadFromJsonAsync<T>(Opt);
            }
            catch (Exception ex) { _analytics.Track("api_exception", ex.Message); if (attempt == 1) return default; await Task.Delay(400); }
        }
        return default;
    }

    public async Task SaveToken(string token) => await SecureStorage.SetAsync("jwt", token);
    public async Task<string?> ReadToken() => await SecureStorage.GetAsync("jwt");
    public void ClearToken() => SecureStorage.Remove("jwt");
    public void SetBaseUrl(string url)
    {
        _settings.ApiBaseUrl = url;
        _http.BaseAddress = new Uri(url);
    }

    private async Task AttachToken()
    {
        var token = await ReadToken();
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(token)
            ? null : new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
}
