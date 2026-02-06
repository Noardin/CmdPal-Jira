namespace Jira.Services.Models;

internal sealed class JiraIssue
{
    public string Key { get; init; } = string.Empty;

    public string Summary { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Priority { get; init; } = string.Empty;

    public string PriorityIconUrl { get; init; } = string.Empty;

    public string ProjectKey { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string AssigneeDisplayName { get; init; } = string.Empty;

    public string BrowseUrl { get; init; } = string.Empty;

    public Epic? EpicIssue { get; init; }
    internal sealed record Epic(string Key, string DisplayName);
}
