using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jira.Services.Dto;

internal sealed class OpenCodeProjectDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("worktree")]
    public string? Worktree { get; init; }
}

internal sealed class OpenCodeCreateSessionRequestDto
{
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;
}

internal sealed class OpenCodeCreateSessionResponseDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }
}

internal sealed class OpenCodeSendMessageRequestDto
{
    [JsonPropertyName("agent")]
    public string Agent { get; init; } = string.Empty;

    [JsonPropertyName("parts")]
    public List<OpenCodeMessagePartDto> Parts { get; init; } = [];
}

internal sealed class OpenCodeMessagePartDto
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;
}
