using Jira.Services.Dto;
using Jira.Services.Models;
using System.Collections.Generic;

namespace Jira.Services.Mappers;

internal interface IJiraDtoMapper
{
    JiraProject ToDomain(JiraProjectDto? dto);

    JiraIssue ToDomain(JiraIssueDto? dto);

    IReadOnlyList<JiraPullRequest> ToDomain(JiraDevStatusIssueDetailResponseDto? dto, string issueId);
}
