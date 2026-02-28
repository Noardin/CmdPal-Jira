using System;
using System.Collections.Generic;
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
            Id = dto?.Id ?? string.Empty,
            Key = key,
            Summary = fields?.Summary ?? string.Empty,
            Description = MapDescription(fields?.Description),
            ProjectKey = fields?.Project?.Key ?? string.Empty,
            Status = fields?.Status?.Name ?? string.Empty,
            AssigneeDisplayName = fields?.Assignee?.DisplayName ?? string.Empty,
            Priority = fields?.Priority?.Name ?? string.Empty,
            PriorityIconUrl = fields?.Priority?.IconUrl ?? string.Empty,
            BrowseUrl = _browseUrlBuilder.Build(key),
            DevelopmentApplicationType = MapDevelopmentApplicationType(fields?.DevelopmentField),
            EpicIssue = fields?.Parent is null
                ? null
                : new JiraIssue.Epic(
                    fields.Parent.Key ?? string.Empty,
                    fields.Parent.Fields?.Summary ?? string.Empty)
        };
    }

    public IReadOnlyList<JiraPullRequest> ToDomain(JiraDevStatusIssueDetailResponseDto? dto, string issueId)
    {
        if (dto?.Detail is null || dto.Detail.Count == 0)
        {
            return Array.Empty<JiraPullRequest>();
        }

        var pullRequests = new List<JiraPullRequest>();
        foreach (var detail in dto.Detail)
        {
            if (detail?.PullRequests is null || detail.PullRequests.Count == 0)
            {
                continue;
            }

            foreach (var pullRequest in detail.PullRequests)
            {
                pullRequests.Add(new JiraPullRequest
                {
                    IssueId = issueId,
                    Id = pullRequest?.Id ?? string.Empty,
                    Name = pullRequest?.Name ?? string.Empty,
                    Status = pullRequest?.Status ?? string.Empty,
                    Url = pullRequest?.Url ?? string.Empty,
                    AuthorName = pullRequest?.Author?.Name ?? string.Empty,
                    AuthorAvatarUrl = pullRequest?.Author?.Avatar ?? string.Empty,
                    SourceBranch = pullRequest?.Source?.Branch ?? string.Empty,
                    DestinationBranch = pullRequest?.Destination?.Branch ?? string.Empty,
                    RepositoryName = pullRequest?.RepositoryName ?? string.Empty,
                    RepositoryUrl = pullRequest?.RepositoryUrl ?? string.Empty,
                    RepositoryAvatarUrl = pullRequest?.RepositoryAvatarUrl ?? string.Empty,
                    LastUpdate = pullRequest?.LastUpdate ?? string.Empty,
                    Reviewers = MapReviewers(pullRequest?.Reviewers),
                });
            }
        }

        return pullRequests;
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

    private static JiraDevelopmentApplicationType MapDevelopmentApplicationType(JsonElement? developmentField)
    {
        if (!developmentField.HasValue)
        {
            return JiraDevelopmentApplicationType.None;
        }

        var value = developmentField.Value;
        var text = value.ValueKind switch
        {
            JsonValueKind.Null => string.Empty,
            JsonValueKind.Undefined => string.Empty,
            JsonValueKind.String => value.GetString() ?? string.Empty,
            _ => value.ToString(),
        };

        if (string.IsNullOrWhiteSpace(text))
        {
            return JiraDevelopmentApplicationType.None;
        }

        if (text.IndexOf("github", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return JiraDevelopmentApplicationType.GitHub;
        }

        if (text.IndexOf("bitbucket", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return JiraDevelopmentApplicationType.Bitbucket;
        }

        return JiraDevelopmentApplicationType.None;
    }

    private static IReadOnlyList<JiraPullRequestReviewer> MapReviewers(List<JiraDevStatusReviewerDto>? reviewers)
    {
        if (reviewers is null || reviewers.Count == 0)
        {
            return Array.Empty<JiraPullRequestReviewer>();
        }

        var mapped = new List<JiraPullRequestReviewer>(reviewers.Count);
        foreach (var reviewer in reviewers)
        {
            var status = reviewer?.Status ?? string.Empty;
            if (string.IsNullOrWhiteSpace(status) && reviewer?.Approved == true)
            {
                status = "APPROVED";
            }

            mapped.Add(new JiraPullRequestReviewer
            {
                Name = reviewer?.Name ?? string.Empty,
                AvatarUrl = reviewer?.Avatar ?? string.Empty,
                Approved = reviewer?.Approved ?? false,
                Status = status,
            });
        }

        return mapped;
    }
}
