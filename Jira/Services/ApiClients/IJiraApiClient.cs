using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jira.Services.Models;

namespace Jira.Services.ApiClients;

internal interface IJiraApiClient
{
    Task<IReadOnlyList<JiraProject>> GetProjectsAsync(int startAt = 0, int maxResults = 50, CancellationToken cancellationToken = default);

    Task<JiraProject?> GetProjectAsync(string projectIdOrKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraIssue>> SearchIssuesAsync(string jql, int maxResults = 50, string? nextPageToken = null, CancellationToken cancellationToken = default);

    Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, CancellationToken cancellationToken = default);

    Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, string[] fields, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraPullRequest>> GetIssuePullRequestsAsync(string issueId, JiraDevelopmentApplicationType applicationType, CancellationToken cancellationToken = default);
}
