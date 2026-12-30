namespace Personnel.Api.Clients;

/// <summary>Typed HttpClient for the Personnel microservice.</summary>
public class PersonnelClient(HttpClient http)
{
    public async Task<RelayResult> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType());
        }

        using var response = await http.SendAsync(request, ct);

        return new RelayResult(
            (int)response.StatusCode,
            response.Content.Headers.ContentType?.ToString(),
            await response.Content.ReadAsByteArrayAsync(ct),
            // Drop the internal host name so callers never see it.
            response.Headers.Location is { IsAbsoluteUri: true } uri ? uri.PathAndQuery : null);
    }
}
