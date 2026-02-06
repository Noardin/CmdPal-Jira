using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jira.Services.Dto;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(List<OpenCodeProjectDto>))]
[JsonSerializable(typeof(OpenCodeCreateSessionRequestDto))]
[JsonSerializable(typeof(OpenCodeCreateSessionResponseDto))]
[JsonSerializable(typeof(OpenCodeSendMessageRequestDto))]
internal partial class OpenCodeJsonSerializerContext : JsonSerializerContext
{
}
