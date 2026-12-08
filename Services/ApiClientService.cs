using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AF_front.Models;

namespace AF_front.Services;

public sealed class ApiClientService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration)
{
    private readonly HttpClient _http =
        httpClientFactory.CreateClient("ActivosFijosApi");

    private readonly string _clientId =
        configuration["Api:ClientId"]
        ?? throw new InvalidOperationException("Falta Api:ClientId.");

    private readonly string _clientSecret =
        configuration["Api:ClientSecret"]
        ?? throw new InvalidOperationException("Falta Api:ClientSecret.");

    private string? _accessToken;
    private string? _cachedScope;
    private DateTimeOffset _expiresAt;

    public async Task<T?> GetAsync<T>(string path, string scope)
    {
        var token = await ObtenerTokenAsync(scope);

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request);
        var envelope = await LeerRespuestaAsync<T>(response);

        return envelope.Datos;
    }

    public async Task<ApiEnvelope<TResponse>> PostAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        string scope)
    {
        var token = await ObtenerTokenAsync(scope);

        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body)
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request);

        return await LeerRespuestaAsync<TResponse>(response);
    }

    public async Task<ApiEnvelope<TResponse>> PutAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        string scope)
    {
        var token = await ObtenerTokenAsync(scope);

        using var request = new HttpRequestMessage(HttpMethod.Put, path)
        {
            Content = JsonContent.Create(body)
        };

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request);

        return await LeerRespuestaAsync<TResponse>(response);
    }

    public async Task<ApiEnvelope<TResponse>> DeleteAsync<TResponse>(
        string path,
        string scope)
    {
        var token = await ObtenerTokenAsync(scope);

        using var request = new HttpRequestMessage(HttpMethod.Delete, path);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request);

        return await LeerRespuestaAsync<TResponse>(response);
    }

    private async Task<string> ObtenerTokenAsync(string scope)
    {
        if (_accessToken is not null &&
            _cachedScope == scope &&
            DateTimeOffset.UtcNow < _expiresAt)
        {
            return _accessToken;
        }

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = _clientId,
                ["client_secret"] = _clientSecret,
                ["scope"] = scope
            });

        using var response =
            await _http.PostAsync("api/auth/token", form);

        var envelope = await LeerRespuestaAsync<TokenData>(response);

        if (envelope.Datos is null)
        {
            throw new InvalidOperationException(
                "El API no devolvió los datos del token.");
        }

        _accessToken = envelope.Datos.AccessToken;
        _cachedScope = scope;
        _expiresAt = DateTimeOffset.UtcNow.AddSeconds(
            Math.Max(0, envelope.Datos.ExpiresIn - 30));

        return _accessToken;
    }

    private static async Task<ApiEnvelope<T>> LeerRespuestaAsync<T>(
        HttpResponseMessage response)
    {
        var contenido = await response.Content.ReadAsStringAsync();
        ApiEnvelope<T>? envelope = null;

        if (!string.IsNullOrWhiteSpace(contenido))
        {
            try
            {
                envelope = JsonSerializer.Deserialize<ApiEnvelope<T>>(
                    contenido,
                    new JsonSerializerOptions(JsonSerializerDefaults.Web));
            }
            catch (JsonException)
            {
                // Se informa el estado HTTP si la respuesta no contiene JSON válido.
            }
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                envelope?.Mensaje ??
                $"El API respondió {(int)response.StatusCode} " +
                $"({response.StatusCode}).");
        }

        if (envelope is null)
        {
            throw new InvalidOperationException(
                $"El API respondió {(int)response.StatusCode}, " +
                "pero sin JSON válido.");
        }

        if (!envelope.Exito)
        {
            throw new InvalidOperationException(envelope.Mensaje);
        }

        return envelope;
    }
}