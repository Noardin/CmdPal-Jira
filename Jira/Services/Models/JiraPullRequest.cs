using System;
using System.Collections.Generic;

namespace Jira.Services.Models;

public sealed class JiraPullRequest
{
    public string IssueId { get; init; } = string.Empty;
    public string Id { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;

    public string AuthorName { get; init; } = string.Empty;

    public string AuthorAvatarUrl { get; init; } = string.Empty;

    public string SourceBranch { get; init; } = string.Empty;

    public string DestinationBranch { get; init; } = string.Empty;

    public string RepositoryName { get; init; } = string.Empty;

    public string RepositoryUrl { get; init; } = string.Empty;

    public string RepositoryAvatarUrl { get; init; } = string.Empty;

    public string LastUpdate { get; init; } = string.Empty;

    public IReadOnlyList<JiraPullRequestReviewer> Reviewers { get; init; } = Array.Empty<JiraPullRequestReviewer>();

    public bool IsApproved()
    {
        if (Reviewers is null || Reviewers.Count == 0)
        {
            return false;
        }

        var approvalCount = 0;
        foreach (var reviewer in Reviewers)
        {
            if (IsNegativeReview(reviewer))
            {
                return false;
            }

            if (reviewer.Approved || IsApprovedStatus(reviewer.Status))
            {
                approvalCount++;
            }
        }

        return approvalCount >= 2;
    }

    private static bool IsApprovedStatus(string? status)
    {
        return string.Equals(status, "APPROVED", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsNegativeReview(JiraPullRequestReviewer reviewer)
    {
        if (!string.IsNullOrWhiteSpace(reviewer.Status))
        {
            if (string.Equals(reviewer.Status, "CHANGES_REQUESTED", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(reviewer.Status, "DECLINED", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(reviewer.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}

public sealed class JiraPullRequestReviewer
{
    public string Name { get; init; } = string.Empty;

    public string AvatarUrl { get; init; } = string.Empty;

    public bool Approved { get; init; }

    public string Status { get; init; } = string.Empty;
}
