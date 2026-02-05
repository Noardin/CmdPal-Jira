namespace Jira.Services.Models;

internal sealed class JiraProject
{
    public string Id { get; init; } = string.Empty;

    public string Key { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;
}
