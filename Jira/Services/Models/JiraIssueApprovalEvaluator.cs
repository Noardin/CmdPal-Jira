using System.Collections.Generic;
using System.Linq;

namespace Jira.Services.Models;

public sealed class JiraIssueApprovalEvaluator : IJiraIssueApprovalEvaluator
{
    public bool IsApproved(JiraIssue issue, IEnumerable<JiraPullRequest> pullRequests)
    {
        if (pullRequests is null)
        {
            return false;
        }

        var list = pullRequests as IReadOnlyList<JiraPullRequest> ?? pullRequests.ToList();
        if (list.Count == 0)
        {
            return false;
        }

        return list.All(pullRequest => pullRequest.IsApproved() && issue.Id == pullRequest.IssueId);
    }
}
