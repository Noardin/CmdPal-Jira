using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Jira.Helpers;
using Jira.Services.Models;

namespace Jira.Services;

internal sealed class OpenCodeApiClient : IOpenCodeApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsOptions _settings;

    public OpenCodeApiClient(HttpClient httpClient, ISettingsOptions settings)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<IReadOnlyList<OpenCodeProject>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, BuildApiUri("project"));

        using var document = await SendForJsonAsync(request, cancellationToken).ConfigureAwait(false);

        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<OpenCodeProject>();
        }

        var results = new List<OpenCodeProject>();
        foreach (var element in document.RootElement.EnumerateArray())
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var worktree = GetString(element, "worktree");
            if (string.IsNullOrWhiteSpace(worktree))
            {
                continue;
            }

            results.Add(new OpenCodeProject
            {
                Id = GetString(element, "id"),
                Name = GetString(element, "name"),
                Worktree = worktree,
            });
        }

        return results;
    }

    public async Task<string> CreateSessionAsync(string title, string projectWorktree, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(projectWorktree))
        {
            throw new ArgumentException("Project worktree is required.", nameof(projectWorktree));
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            BuildApiUri($"session?directory={Uri.EscapeDataString(projectWorktree)}"))
        {
            Content = CreateJsonContent(writer =>
            {
                writer.WriteStartObject();
                writer.WriteString("title", title);
                writer.WriteEndObject();
            }),
        };

        using var document = await SendForJsonAsync(request, cancellationToken).ConfigureAwait(false);

        if (!document.RootElement.TryGetProperty("id", out var idProp))
        {
            throw new OpenCodeApiException("OpenCode create session returned no id.");
        }

        var sessionId = idProp.GetString();
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new OpenCodeApiException("OpenCode session id is empty.");
        }

        return sessionId;
    }

    public async Task SendTextMessageAsync(string sessionId, string agent, string text, string projectWorktree, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            throw new ArgumentException("Session id is required.", nameof(sessionId));
        }

        if (string.IsNullOrWhiteSpace(agent))
        {
            throw new ArgumentException("Agent is required.", nameof(agent));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Text is required.", nameof(text));
        }

        if (string.IsNullOrWhiteSpace(projectWorktree))
        {
            throw new ArgumentException("Project worktree is required.", nameof(projectWorktree));
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            BuildApiUri($"session/{Uri.EscapeDataString(sessionId)}/message?directory={Uri.EscapeDataString(projectWorktree)}"))
        {
            Content = CreateJsonContent(writer =>
            {
                writer.WriteStartObject();
                writer.WriteString("agent", agent);
                writer.WritePropertyName("parts");
                writer.WriteStartArray();
                writer.WriteStartObject();
                writer.WriteString("type", "text");
                writer.WriteString("text", text);
                writer.WriteEndObject();
                writer.WriteEndArray();
                writer.WriteEndObject();
            }),
        };

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    public string CreateSessionUrl(string sessionId, string projectWorktree)
    {
        var bytes = Encoding.UTF8.GetBytes(projectWorktree);
        string encodedWorktree = Convert.ToBase64String(bytes);
        return BuildApiUri($"{encodedWorktree}/session/{sessionId}").AbsoluteUri;
    }
    

    private async Task<JsonDocument> SendForJsonAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonDocument.ParseAsync(contentStream, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private Uri BuildApiUri(string relativePath)
    {
        var normalizedBase = GetNormalizedBaseUriOrThrow();
        return new Uri(normalizedBase, relativePath.TrimStart('/'));
    }

    private Uri GetNormalizedBaseUriOrThrow()
    {
        var host = _settings.OpenCodeServerHost?.Trim();
        if (string.IsNullOrWhiteSpace(host))
        {
            throw new InvalidOperationException("OpenCode server host must be configured.");
        }

        var rawPort = _settings.OpenCodeServerPort?.Trim();
        if (!int.TryParse(rawPort, NumberStyles.None, CultureInfo.InvariantCulture, out var port) || port < 1 || port > 65535)
        {
            throw new InvalidOperationException("OpenCode server port must be a valid number between 1 and 65535.");
        }

        if (!Uri.TryCreate($"http://{host}:{port}/", UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException("OpenCode server host is invalid.");
        }

        return baseUri;
    }

    private static HttpContent CreateJsonContent(Action<Utf8JsonWriter> write)
    {
        using var ms = new MemoryStream();
        using var writer = new Utf8JsonWriter(ms);
        write(writer);
        writer.Flush();

        var content = new ByteArrayContent(ms.ToArray());
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        return content;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var trimmed = body.Length > 2048 ? body.Substring(0, 2048) : body;
        throw new OpenCodeApiException(response.StatusCode, $"OpenCode API request failed ({(int)response.StatusCode}). {trimmed}");
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        if (!element.TryGetProperty(propertyName, out var value))
        {
            return string.Empty;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetString() ?? string.Empty : value.ToString();
    }

}
