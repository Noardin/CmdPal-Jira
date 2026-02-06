using System;
using Jira.Services.Dto;
using Jira.Services.Models;

namespace Jira.Services.Mappers;

internal static class OpenCodeDtoMapper
{
    public static OpenCodeProject? ToDomain(OpenCodeProjectDto? dto)
    {
        var worktree = dto?.Worktree ?? string.Empty;
        if (string.IsNullOrWhiteSpace(worktree))
        {
            return null;
        }

        return new OpenCodeProject
        {
            Id = dto?.Id ?? string.Empty,
            Name = dto?.Name ?? string.Empty,
            Worktree = worktree,
        };
    }
}
