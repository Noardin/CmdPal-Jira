using System.Collections.Generic;
using System.Linq;
using System;

namespace Jira.Services.Models;

public sealed class JiraIssueApprovalEvaluator : IJiraIssueApprovalEvaluator
{
    public bool IsApproved(JiraIssue issue, IEnumerable<JiraPullRequest> pullRequests)
    {
        var list = ToList(pullRequests);
        return IsApproved(issue, list);
    }

    public JiraIssuePullRequestStatus GetStatus(JiraIssue issue, IEnumerable<JiraPullRequest> pullRequests)
    {
        var list = ToList(pullRequests);
        if (list.Count == 0)
        {
            return JiraIssuePullRequestStatus.None;
        }

        var anyOpen = list.Any(pr => pr is not null && IsOpen(pr.Status));
        var allMerged = list.All(pr => pr is not null && IsMerged(pr.Status));

        var issueStatus = issue.Status?.Trim() ?? string.Empty;
        var issueClosed = IsIssueStatus(issueStatus, "Closed");
        var issueResolved = IsIssueStatus(issueStatus, "Resolved");
        var issueUnderReview = IsIssueStatus(issueStatus, "Under review");
        var anyChangesRequested = HasChangesRequested(list);
        var isApproved = IsApproved(issue, list);

        if (issueClosed && allMerged)
        {
            return JiraIssuePullRequestStatus.Deployed;
        }

        if (issueResolved && allMerged)
        {
            return JiraIssuePullRequestStatus.WaitingDeploy;
        }

        if (issueUnderReview && anyChangesRequested)
        {
            return JiraIssuePullRequestStatus.ChangeRequested;
        }

        if (issueUnderReview && isApproved && !allMerged)
        {
            return JiraIssuePullRequestStatus.ReadyToMerge;
        }

        if (issueUnderReview && anyOpen)
        {
            return JiraIssuePullRequestStatus.WaitingReview;
        }

        if (!issueUnderReview && anyOpen)
        {
            return JiraIssuePullRequestStatus.Error;
        }

        return JiraIssuePullRequestStatus.None;
    }

    private static IReadOnlyList<JiraPullRequest> ToList(IEnumerable<JiraPullRequest> pullRequests)
    {
        if (pullRequests is null)
        {
            return [];
        }

        return pullRequests as IReadOnlyList<JiraPullRequest> ?? pullRequests.ToList();
    }

    private static bool IsApproved(JiraIssue issue, IReadOnlyList<JiraPullRequest> pullRequests)
    {
        if (pullRequests.Count == 0)
        {
            return false;
        }

        return pullRequests.All(pullRequest => pullRequest.IsApproved() && issue.Id == pullRequest.IssueId);
    }

    private static bool IsIssueStatus(string status, string expected)
    {
        return string.Equals(status, expected, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsOpen(string status)
    {
        return IsPullRequestStatus(status, "OPEN") || IsPullRequestStatus(status, "OPENED");
    }

    private static bool IsMerged(string status)
    {
        return IsPullRequestStatus(status, "MERGED");
    }

    private static bool IsPullRequestStatus(string? status, string expected)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        return string.Equals(status.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasChangesRequested(IReadOnlyList<JiraPullRequest> pullRequests)
    {
        foreach (var pullRequest in pullRequests)
        {
            if (pullRequest?.Reviewers is null || pullRequest.Reviewers.Count == 0)
            {
                continue;
            }

            foreach (var reviewer in pullRequest.Reviewers)
            {
                var status = reviewer?.Status?.Trim();
                if (string.IsNullOrWhiteSpace(status))
                {
                    continue;
                }

                if (IsReviewerStatus(status, "CHANGES_REQUESTED")
                    || IsReviewerStatus(status, "DECLINED")
                    || IsReviewerStatus(status, "REJECTED"))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsReviewerStatus(string status, string expected)
    {
        return string.Equals(status, expected, StringComparison.OrdinalIgnoreCase);
    }
}
