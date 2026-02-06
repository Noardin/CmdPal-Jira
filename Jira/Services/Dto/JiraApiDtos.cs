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
