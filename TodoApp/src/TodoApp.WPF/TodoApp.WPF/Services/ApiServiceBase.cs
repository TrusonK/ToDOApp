using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace TodoApp.WPF.Services;

public abstract class ApiServiceBase
{
    protected readonly HttpClient _httpClient;
    protected readonly JsonSerializerOptions _jsonOptions;

    protected ApiServiceBase(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    protected async Task<T?> GetAsync<T>(string uri)
    {
        var response = await _httpClient.GetAsync(uri);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    protected async Task<T?> PostAsync<T>(string uri, object data)
    {
        var response = await _httpClient.PostAsJsonAsync(uri, data, _jsonOptions);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    protected async Task<bool> PutAsync(string uri, object data)
    {
        var response = await _httpClient.PutAsJsonAsync(uri, data, _jsonOptions);
        return response.IsSuccessStatusCode;
    }

    protected async Task<bool> DeleteAsync(string uri)
    {
        var response = await _httpClient.DeleteAsync(uri);
        return response.IsSuccessStatusCode;
    }

    protected async Task<T?> PatchAsync<T>(string uri, object data)
    {
        var request = new HttpRequestMessage(new HttpMethod("PATCH"), uri)
        {
            Content = JsonContent.Create(data, options: _jsonOptions)
        };
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }
}