using System;
using System.Collections.Generic;
using System.Linq;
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

internal sealed class JiraApiClient : IJiraApiClient
{
    //customfield_10000 - development
    private static readonly string[] IssueFields = new[] { "summary", "project", "status", "assignee", "priority", "parent", "customfield_10000" };
    private static readonly string[] IssueDetailFields = new[] { "summary", "project", "status", "assignee", "description", "priority", "customfield_10000" };
    private static readonly string IssueDetailFieldsCsv = IssueDetailFields.Aggregate((acc, field) => acc + "," + field);
    private readonly HttpClient _httpClient;
    private readonly ISettingsOptions _settings;
    private readonly IJiraDtoMapper _mapper;

    public JiraApiClient(HttpClient httpClient, ISettingsOptions settings, IJiraDtoMapper mapper)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<IReadOnlyList<JiraProject>> GetProjectsAsync(int startAt = 0, int maxResults = 50, CancellationToken cancellationToken = default)
    {
        var response = await GetAsync<JiraProjectSearchResponseDto>(
            $"rest/api/3/project/search?startAt={startAt}&maxResults={maxResults}",
            JiraJsonSerializerContext.Default.JiraProjectSearchResponseDto,
            cancellationToken).ConfigureAwait(false);

        if (response?.Values is null || response.Values.Count == 0)
        {
            return Array.Empty<JiraProject>();
        }

        return response.Values.Select(_mapper.ToDomain).ToList();
    }

    public async Task<JiraProject?> GetProjectAsync(string projectIdOrKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(projectIdOrKey))
        {
            throw new ArgumentException("Project id or key is required.", nameof(projectIdOrKey));
        }

        var dto = await GetAsync<JiraProjectDto>(
            $"rest/api/3/project/{Uri.EscapeDataString(projectIdOrKey)}",
            JiraJsonSerializerContext.Default.JiraProjectDto,
            cancellationToken).ConfigureAwait(false);

        return dto is null ? null : _mapper.ToDomain(dto);
    }

    public async Task<IReadOnlyList<JiraIssue>> SearchIssuesAsync(string jql, int maxResults = 50, string? nextPageToken = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(jql))
        {
            throw new ArgumentException("JQL is required.", nameof(jql));
        }

        var payload = new JiraSearchJqlRequestDto
        {
            Jql = jql,
            MaxResults = maxResults,
            NextPageToken = nextPageToken,
            Fields = IssueFields,
        };

        var response = await PostAsync<JiraSearchJqlRequestDto, JiraIssueSearchResponseDto>(
            "rest/api/3/search/jql",
            payload,
            JiraJsonSerializerContext.Default.JiraSearchJqlRequestDto,
            JiraJsonSerializerContext.Default.JiraIssueSearchResponseDto,
            cancellationToken).ConfigureAwait(false);

        if (response?.Issues is null || response.Issues.Count == 0)
        {
            return Array.Empty<JiraIssue>();
        }

        return response.Issues
            .Select(_mapper.ToDomain)
            .ToList();
    }

    public async Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueIdOrKey))
        {
            throw new ArgumentException("Issue id or key is required.", nameof(issueIdOrKey));
        }

        var dto = await GetAsync<JiraIssueDto>(
            $"rest/api/3/issue/{Uri.EscapeDataString(issueIdOrKey)}?fields={IssueDetailFieldsCsv}",
            JiraJsonSerializerContext.Default.JiraIssueDto,
            cancellationToken).ConfigureAwait(false);

        return dto is null ? null : _mapper.ToDomain(dto);
    }

    public async Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, string[] fields, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueIdOrKey))
        {
            throw new ArgumentException("Issue id or key is required.", nameof(issueIdOrKey));
        }

        var fieldsCsv = fields.Aggregate((acc, field) => acc + "," + field);

        var dto = await GetAsync<JiraIssueDto>(
            $"rest/api/3/issue/{Uri.EscapeDataString(issueIdOrKey)}?fields={fieldsCsv}",
            JiraJsonSerializerContext.Default.JiraIssueDto,
            cancellationToken).ConfigureAwait(false);

        return dto is null ? null : _mapper.ToDomain(dto);
    }

    public async Task<IReadOnlyList<JiraPullRequest>> GetIssuePullRequestsAsync(
        string issueId,
        JiraDevelopmentApplicationType applicationType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueId))
        {
            throw new ArgumentException("Issue id is required.", nameof(issueId));
        }

        if (applicationType == JiraDevelopmentApplicationType.None)
        {
            throw new ArgumentException("Application type is required.", nameof(applicationType));
        }

        var normalizedApplicationType = applicationType switch
        {
            JiraDevelopmentApplicationType.Bitbucket => "bitbucket",
            JiraDevelopmentApplicationType.GitHub => "GitHub",
            _ => throw new ArgumentOutOfRangeException(nameof(applicationType), applicationType, "Unsupported application type."),
        };

        var relativePath =
            $"rest/dev-status/1.0/issue/detail?issueId={Uri.EscapeDataString(issueId)}&applicationType={Uri.EscapeDataString(normalizedApplicationType)}&dataType=pullrequest";

        var response = await GetAsync<JiraDevStatusIssueDetailResponseDto>(
            relativePath,
            JiraJsonSerializerContext.Default.JiraDevStatusIssueDetailResponseDto,
            cancellationToken).ConfigureAwait(false);

        return _mapper.ToDomain(response, issueId);
    }

    private async Task<T?> GetAsync<T>(string relativePath, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, BuildApiUri(relativePath));
        return await SendForObjectAsync(request, typeInfo, cancellationToken).ConfigureAwait(false);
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

    private async Task<T?> SendForObjectAsync<T>(HttpRequestMessage request, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonSerializer.DeserializeAsync(contentStream, typeInfo, cancellationToken).ConfigureAwait(false);
    }

    private Uri BuildApiUri(string relativePath)
    {
        var normalizedBase = GetNormalizedBaseUriOrThrow();
        return new Uri(normalizedBase, relativePath);
    }

    private Uri GetNormalizedBaseUriOrThrow()
    {
        var baseUrl = _settings.JiraBaseUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("Jira base URL must be configured.");
        }

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException("Jira base URL must be an absolute URL.");
        }

        return new Uri(baseUri.ToString().TrimEnd('/') + "/", UriKind.Absolute);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var trimmed = body.Length > 2048 ? body.Substring(0, 2048) : body;
        throw new JiraApiException(response.StatusCode, $"Jira API request failed ({(int)response.StatusCode}). {trimmed}");
    }

}
