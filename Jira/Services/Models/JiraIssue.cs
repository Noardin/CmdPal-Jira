namespace Jira.Services.Models;

public sealed class JiraIssue
{
    public string Id { get; init; } = string.Empty;

    public string Key { get; init; } = string.Empty;

    public string Summary { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Priority { get; init; } = string.Empty;

    public string PriorityIconUrl { get; init; } = string.Empty;

    public string ProjectKey { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string AssigneeDisplayName { get; init; } = string.Empty;

    public string BrowseUrl { get; init; } = string.Empty;

    public JiraDevelopmentApplicationType DevelopmentApplicationType { get; init; } = JiraDevelopmentApplicationType.None;

    public JiraIssuePullRequestStatus PullRequestStatus { get; set; } = JiraIssuePullRequestStatus.None;

    public Epic? EpicIssue { get; init; }
    public sealed record Epic(string Key, string DisplayName);
}

public enum JiraDevelopmentApplicationType
{
    None = 0,
    Bitbucket = 1,
    GitHub = 2
}
