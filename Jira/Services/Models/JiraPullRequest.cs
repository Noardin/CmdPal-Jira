using System;
using System.Collections.Generic;

namespace Jira.Services.Models;

public sealed class JiraPullRequest
{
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
}

public sealed class JiraPullRequestReviewer
{
    public string Name { get; init; } = string.Empty;

    public string AvatarUrl { get; init; } = string.Empty;

    public bool Approved { get; init; }

    public string Status { get; init; } = string.Empty;
}
