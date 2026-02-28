using System;
using System.Collections.Generic;
using System.Linq;
using Jira.Services;
using Jira.Services.Exceptions;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira.Pages;

internal sealed class OpenCodeProjectPickerPage : ListPage
{
    private readonly IOpenCodeService _openCodeService;
    private readonly string _issueKey;
    private readonly string _issueSummary;

    private IReadOnlyList<OpenCodeProject> _projects = Array.Empty<OpenCodeProject>();
    private readonly object _lock = new();

    public OpenCodeProjectPickerPage(IOpenCodeService openCodeService, string issueKey, string issueSummary)
    {
        _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
        _issueKey = issueKey ?? throw new ArgumentNullException(nameof(issueKey));
        _issueSummary = issueSummary ?? string.Empty;

        Title = "Select OpenCode project";
        Name = "Select";

        BuildProjects();
    }

    public override IListItem[] GetItems()
    {
        lock (_lock)
        {
            return _projects
                .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .Select(p => new ListItem(new CreateOpenCodeSessionCommand(_openCodeService, _issueKey, _issueSummary, p.Worktree))
                {
                    Title = BuildProjectName(p),
                    Subtitle = p.Worktree,
                })
                .ToArray();
        }
    }

    private async void BuildProjects()
    {
        IsLoading = true;
        try
        {
            var projects = await _openCodeService.GetProjectsAsync().ConfigureAwait(false);
            lock (_lock)
            {
                _projects = projects;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string BuildProjectName(OpenCodeProject project)
    {
        if (project.Id == "global") return "global";
        return string.IsNullOrWhiteSpace(project.Name) ? project.Worktree : project.Name;
    }

    private sealed class CreateOpenCodeSessionCommand : InvokableCommand
    {
        private readonly IOpenCodeService _openCodeService;
        private readonly string _issueKey;
        private readonly string _issueSummary;
        private readonly string _projectWorktree;

        public CreateOpenCodeSessionCommand(IOpenCodeService openCodeService, string issueKey, string issueSummary, string projectWorktree)
        {
            _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
            _issueKey = issueKey ?? throw new ArgumentNullException(nameof(issueKey));
            _issueSummary = issueSummary ?? string.Empty;
            _projectWorktree = projectWorktree ?? throw new ArgumentNullException(nameof(projectWorktree));

            Name = "Create OpenCode session";
        }

        public override ICommandResult Invoke()
        {
            try
            {
                var shareUrl = _openCodeService
                    .CreateSessionForIssueAsync(_issueKey, _issueSummary, _projectWorktree)
                    .GetAwaiter()
                    .GetResult();

                return new OpenUrlCommand(shareUrl).Invoke();
            }
            catch (InvalidOperationException ex)
            {
                return CommandResult.ShowToast(ex.Message);
            }
            catch (OpenCodeApiException ex)
            {
                return CommandResult.ShowToast(ex.Message);
            }
            catch (Exception)
            {
                return CommandResult.ShowToast("Failed to create OpenCode session.");
            }
        }
    }
}
