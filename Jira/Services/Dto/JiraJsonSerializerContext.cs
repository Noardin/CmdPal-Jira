using System.Text.Json.Serialization;

namespace Jira.Services.Dto;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(JiraProjectSearchResponseDto))]
[JsonSerializable(typeof(JiraProjectDto))]
[JsonSerializable(typeof(JiraIssueSearchResponseDto))]
[JsonSerializable(typeof(JiraIssueDto))]
[JsonSerializable(typeof(JiraSearchJqlRequestDto))]
[JsonSerializable(typeof(JiraDevStatusIssueDetailResponseDto))]
internal partial class JiraJsonSerializerContext : JsonSerializerContext
{
}
