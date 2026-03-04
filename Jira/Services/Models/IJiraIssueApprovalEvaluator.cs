using System.Collections.Generic;

namespace Jira.Services.Models
{
    public interface IJiraIssueApprovalEvaluator
    {
        bool IsApproved(JiraIssue issue, IEnumerable<JiraPullRequest> pullRequests);

        JiraIssuePullRequestStatus GetStatus(JiraIssue issue, IEnumerable<JiraPullRequest> pullRequests);
    }
}
