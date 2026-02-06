using System;
using System.Text.Json;
using Jira.Services.Dto;
using Jira.Services.Models;

namespace Jira.Services.Mappers;

internal sealed class JiraDtoMapper : IJiraDtoMapper
{
    private readonly IAdfDescriptionRenderer _descriptionRenderer;
    private readonly IJiraIssueBrowseUrlBuilder _browseUrlBuilder;

    public JiraDtoMapper(IAdfDescriptionRenderer descriptionRenderer, IJiraIssueBrowseUrlBuilder browseUrlBuilder)
    {
        _descriptionRenderer = descriptionRenderer ?? throw new ArgumentNullException(nameof(descriptionRenderer));
        _browseUrlBuilder = browseUrlBuilder ?? throw new ArgumentNullException(nameof(browseUrlBuilder));
    }

    public JiraProject ToDomain(JiraProjectDto? dto)
    {
        return new JiraProject
        {
            Id = dto?.Id ?? string.Empty,
            Key = dto?.Key ?? string.Empty,
            Name = dto?.Name ?? string.Empty,
        };
    }

    public JiraIssue ToDomain(JiraIssueDto? dto)
    {
        var key = dto?.Key ?? string.Empty;
        var fields = dto?.Fields;

        return new JiraIssue
        {
            Key = key,
            Summary = fields?.Summary ?? string.Empty,
            Description = MapDescription(fields?.Description),
            ProjectKey = fields?.Project?.Key ?? string.Empty,
            Status = fields?.Status?.Name ?? string.Empty,
            AssigneeDisplayName = fields?.Assignee?.DisplayName ?? string.Empty,
            Priority = fields?.Priority?.Name ?? string.Empty,
            PriorityIconUrl = fields?.Priority?.IconUrl ?? string.Empty,
            BrowseUrl = _browseUrlBuilder.Build(key),
            EpicIssue = fields?.Parent is null
                ? null
                : new JiraIssue.Epic(
                    fields.Parent.Key ?? string.Empty,
                    fields.Parent.Fields?.Summary ?? string.Empty)
        };
    }

    private string MapDescription(JsonElement? description)
    {
        if (!description.HasValue)
        {
            return string.Empty;
        }

        var value = description.Value;
        return value.ValueKind switch
        {
            JsonValueKind.Null => string.Empty,
            JsonValueKind.Undefined => string.Empty,
            JsonValueKind.String => value.GetString() ?? string.Empty,
            JsonValueKind.Object => Normalize(_descriptionRenderer.Render(value)),
            _ => value.ToString(),
        };
    }

    private static string Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value;
    }
}
