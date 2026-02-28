using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Jira.Helpers;
using Jira.Services.Dto;
using Jira.Services.Exceptions;
using Jira.Services.Mappers;
using Jira.Services.Models;

namespace Jira.Services.ApiClients;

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
        var projects = await GetAsync(
            "project",
            OpenCodeJsonSerializerContext.Default.ListOpenCodeProjectDto,
            cancellationToken).ConfigureAwait(false);

        if (projects is null || projects.Count == 0)
        {
            return Array.Empty<OpenCodeProject>();
        }

        var results = new List<OpenCodeProject>(projects.Count);
        foreach (var project in projects)
        {
            var mapped = OpenCodeDtoMapper.ToDomain(project);
            if (mapped is null)
            {
                continue;
            }

            results.Add(mapped);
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

        var payload = new OpenCodeCreateSessionRequestDto
        {
            Title = title,
        };

        var response = await PostAsync(
            $"session?directory={Uri.EscapeDataString(projectWorktree)}",
            payload,
            OpenCodeJsonSerializerContext.Default.OpenCodeCreateSessionRequestDto,
            OpenCodeJsonSerializerContext.Default.OpenCodeCreateSessionResponseDto,
            cancellationToken).ConfigureAwait(false);

        var sessionId = response?.Id;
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

        var payload = new OpenCodeSendMessageRequestDto
        {
            Agent = agent,
            Parts =
            [
                new OpenCodeMessagePartDto
                {
                    Type = "text",
                    Text = text,
                },
            ],
        };

        await PostNoResponseAsync(
            $"session/{Uri.EscapeDataString(sessionId)}/message?directory={Uri.EscapeDataString(projectWorktree)}",
            payload,
            OpenCodeJsonSerializerContext.Default.OpenCodeSendMessageRequestDto,
            cancellationToken).ConfigureAwait(false);
    }

    public string CreateSessionUrl(string sessionId, string projectWorktree)
    {
        var bytes = Encoding.UTF8.GetBytes(projectWorktree);
        string encodedWorktree = Convert.ToBase64String(bytes);
        return BuildApiUri($"{encodedWorktree}/session/{sessionId}").AbsoluteUri;
    }
    

    private async Task<T?> GetAsync<T>(string relativePath, JsonTypeInfo<T> responseTypeInfo, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, BuildApiUri(relativePath));
        return await SendForObjectAsync(request, responseTypeInfo, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest payload,
        JsonTypeInfo<TRequest> requestTypeInfo,
        JsonTypeInfo<TResponse> responseTypeInfo,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, BuildApiUri(relativePath))
        {
            Content = new StringContent(JsonSerializer.Serialize(payload, requestTypeInfo), Encoding.UTF8, "application/json"),
        };

        return await SendForObjectAsync(request, responseTypeInfo, cancellationToken).ConfigureAwait(false);
    }

    private async Task PostNoResponseAsync<TRequest>(
        string relativePath,
        TRequest payload,
        JsonTypeInfo<TRequest> requestTypeInfo,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, BuildApiUri(relativePath))
        {
            Content = new StringContent(JsonSerializer.Serialize(payload, requestTypeInfo), Encoding.UTF8, "application/json"),
        };

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
    }

    private async Task<T?> SendForObjectAsync<T>(HttpRequestMessage request, JsonTypeInfo<T> responseTypeInfo, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonSerializer.DeserializeAsync(contentStream, responseTypeInfo, cancellationToken).ConfigureAwait(false);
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

}
