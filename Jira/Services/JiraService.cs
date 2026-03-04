using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jira.Services.ApiClients;
using Jira.Services.Models;

namespace Jira.Services;

internal sealed class JiraService : IJiraService
{
    private readonly IJiraApiClient _apiClient;

    public JiraService(IJiraApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<IReadOnlyList<JiraProject>> GetAllProjectsAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetProjectsAsync(cancellationToken: cancellationToken);
    }

    public Task<IReadOnlyList<JiraIssue>> GetIssuesByProjectAsync(string projectKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(projectKey))
        {
            throw new ArgumentException("Project key is required.", nameof(projectKey));
        }

        var jql = $"project = {projectKey} AND updated >= -2M ORDER BY updated DESC";
        return _apiClient.SearchIssuesAsync(jql, cancellationToken: cancellationToken);
    }

    public Task<IReadOnlyList<JiraIssue>> GetMyIssuesAsync(CancellationToken cancellationToken = default)
    {
        var jql = "assignee = currentUser() and status NOT IN (\"Resolved\", \"Closed\", \"Realized\") AND updated >= -60d ORDER BY updated DESC";
        return _apiClient.SearchIssuesAsync(jql, cancellationToken: cancellationToken);
    }

    public Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueIdOrKey))
        {
            throw new ArgumentException("Issue id or key is required.", nameof(issueIdOrKey));
        }

        return _apiClient.GetIssueAsync(issueIdOrKey, cancellationToken);
    }

    public Task<IReadOnlyList<JiraPullRequest>> GetIssuePullRequestsAsync(
        string issueId,
        JiraDevelopmentApplicationType applicationType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueId))
        {
            throw new ArgumentException("Issue id is required.", nameof(issueId));
        }

        return _apiClient.GetIssuePullRequestsAsync(issueId, applicationType, cancellationToken);
    }

    public Task<IReadOnlyList<JiraIssue>> GetIssuesPendingReleaseAsync(CancellationToken cancellationToken = default)
    {
        var jql = "assignee = currentUser() and status IN (\"Resolved\", \"Under review\", \"Closed\") AND updated >= -60d ORDER BY updated DESC";
        return _apiClient.SearchIssuesAsync(jql, cancellationToken: cancellationToken);
    }
}
