using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jira.Services.Dto;

internal sealed class JiraProjectSearchResponseDto
{
    [JsonPropertyName("values")]
    public List<JiraProjectDto>? Values { get; init; }
}

internal sealed class JiraSearchJqlRequestDto
{
    [JsonPropertyName("jql")]
    public string Jql { get; init; } = string.Empty;

    [JsonPropertyName("maxResults")]
    public int MaxResults { get; init; }

    [JsonPropertyName("nextPageToken")]
    public string? NextPageToken { get; init; }

    [JsonPropertyName("fields")]
    public string[] Fields { get; init; } = [];
}

internal sealed class JiraIssueSearchResponseDto
{
    [JsonPropertyName("issues")]
    public List<JiraIssueDto>? Issues { get; init; }
}

internal sealed class JiraProjectDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

internal sealed class JiraIssueDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("fields")]
    public JiraIssueFieldsDto? Fields { get; init; }
}

internal sealed class JiraIssueFieldsDto
{
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    [JsonPropertyName("description")]
    public JsonElement? Description { get; init; }

    [JsonPropertyName("project")]
    public JiraProjectRefDto? Project { get; init; }

    [JsonPropertyName("status")]
    public JiraNameRefDto? Status { get; init; }

    [JsonPropertyName("assignee")]
    public JiraDisplayNameRefDto? Assignee { get; init; }

    [JsonPropertyName("priority")]
    public JiraPriorityDto? Priority { get; init; }

    [JsonPropertyName("parent")]
    public JiraIssueParentDto? Parent { get; init; }

    [JsonPropertyName("customfield_10000")]
    public JsonElement? DevelopmentField { get; init; }
}

internal sealed class JiraProjectRefDto
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }
}

internal sealed class JiraNameRefDto
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}

internal sealed class JiraDisplayNameRefDto
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }
}

internal sealed class JiraPriorityDto
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("iconUrl")]
    public string? IconUrl { get; init; }
}

internal sealed class JiraIssueParentDto
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("fields")]
    public JiraIssueParentFieldsDto? Fields { get; init; }
}

internal sealed class JiraIssueParentFieldsDto
{
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }
}

internal sealed class JiraDevStatusIssueDetailResponseDto
{
    [JsonPropertyName("detail")]
    public List<JiraDevStatusIssueDetailDto>? Detail { get; init; }
}

internal sealed class JiraDevStatusIssueDetailDto
{
    [JsonPropertyName("pullRequests")]
    public List<JiraDevStatusPullRequestDto>? PullRequests { get; init; }
}

internal sealed class JiraDevStatusPullRequestDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonPropertyName("author")]
    public JiraDevStatusUserDto? Author { get; init; }

    [JsonPropertyName("source")]
    public JiraDevStatusBranchDto? Source { get; init; }

    [JsonPropertyName("destination")]
    public JiraDevStatusBranchDto? Destination { get; init; }

    [JsonPropertyName("reviewers")]
    public List<JiraDevStatusReviewerDto>? Reviewers { get; init; }

    [JsonPropertyName("lastUpdate")]
    public string? LastUpdate { get; init; }

    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; init; }

    [JsonPropertyName("repositoryUrl")]
    public string? RepositoryUrl { get; init; }

    [JsonPropertyName("repositoryAvatarUrl")]
    public string? RepositoryAvatarUrl { get; init; }
}

internal sealed class JiraDevStatusUserDto
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("avatar")]
    public string? Avatar { get; init; }
}

internal sealed class JiraDevStatusBranchDto
{
    [JsonPropertyName("branch")]
    public string? Branch { get; init; }

    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

internal sealed class JiraDevStatusReviewerDto
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("avatar")]
    public string? Avatar { get; init; }

    [JsonPropertyName("approved")]
    public bool? Approved { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }
}
