using System.Net.Http.Json;
using System.Text.Json;
using UsersConsole.Exceptions;
using UsersConsole.Models;

namespace UsersConsole.Infrastructure;

public class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;

    // HTTPCLIENT: one configured instance is passed in and reused for every request.
    public ApiClient(HttpClient http) => _http = http;

    // GENERICS + ASYNC/AWAIT: download JSON from any endpoint and convert it to T.
    public async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            using HttpResponseMessage response = await _http.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
                throw new ApiException($"Server returned {(int)response.StatusCode} {response.ReasonPhrase}", (int)response.StatusCode);

            T? data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
            return new ApiResponse<T> { Data = data, StatusCode = (int)response.StatusCode };
        }
        catch (HttpRequestException ex)   // no internet, unknown host, ...
        {
            throw new ApiException("Network error: " + ex.Message, null, ex);
        }
        catch (TaskCanceledException ex)  // HttpClient timeout
        {
            throw new ApiException("The request timed out.", null, ex);
        }
        catch (JsonException ex)          // response was not the JSON we expected
        {
            throw new ApiException("Could not read the JSON: " + ex.Message, null, ex);
        }
    }
}
