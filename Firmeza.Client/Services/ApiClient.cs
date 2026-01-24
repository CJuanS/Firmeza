using System.Net.Http.Headers;

namespace Firmeza.Client.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public void SetToken(string token)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<string> GetAsync(string url)
    {
        return await _http.GetStringAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync(string url, HttpContent content)
    {
        return await _http.PostAsync(url, content);
    }
    public async Task<HttpResponseMessage> PutAsync(string url, HttpContent content)
    {
        return await _http.PutAsync(url, content);
    }
    public async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        return await _http.DeleteAsync(url);
    }

}