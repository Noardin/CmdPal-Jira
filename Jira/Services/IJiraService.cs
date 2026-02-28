using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jira.Services.Models;

namespace Jira.Services;

internal interface IJiraService
{
    Task<IReadOnlyList<JiraProject>> GetAllProjectsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraIssue>> GetIssuesByProjectAsync(string projectKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraIssue>> GetMyIssuesAsync(CancellationToken cancellationToken = default);

    Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraIssue>> GetIssuesPendingReleaseAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JiraPullRequest>> GetIssuePullRequestsAsync(string issueId, JiraDevelopmentApplicationType applicationType, CancellationToken cancellationToken = default);

}
