using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Jira.Helpers;
using Jira.Pages;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira.Items;

internal sealed class JiraIssueListItem : ListItem
{
    private readonly IJiraService _jiraService;
    private readonly IOpenCodeService _openCodeService;
    private readonly string _issueKey;
    private readonly object _lock = new();
    private IDetails? _details;
    private bool _loadRequested;

    public JiraIssueListItem(JiraIssue issue, IJiraService jiraService, IOpenCodeService openCodeService, IIssueTagFactory tagFactory, bool openCodeEnabled)
    {
        ArgumentNullException.ThrowIfNull(issue);

        _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
        _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
        _issueKey = issue.Key;
        Title = issue.Summary;
        Subtitle = issue.Key;
        Tags = tagFactory?.CreateTags(issue) ?? [];
        Command = new OpenUrlCommand(issue.BrowseUrl);

        var commands = new List<CommandContextItem>
        {
            new CommandContextItem(new CopyTextCommand(BuildGitBranchCommand(issue.Summary)))
            {
                Title = "Git branch",
                Subtitle = "Copy git checkout -b ...",
            },
        };

        if (openCodeEnabled)
        {
            commands.Add(new CommandContextItem(new OpenCodeProjectPickerPage(_openCodeService, issue.Key, issue.Summary))
            {
                Title = "New session",
                Subtitle = "Choose project",
            });
        }

        MoreCommands = [.. commands];
    }

    private static string BuildGitBranchCommand(string summary)
    {
        var branch = SlugifyForBranch(summary);
        if (string.IsNullOrWhiteSpace(branch))
        {
            branch = "jira-issue";
        }

        return $"git checkout -b {branch}";
    }

    private static string SlugifyForBranch(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var sb = new StringBuilder(value.Length);
        var prevDash = false;

        foreach (var c in value)
        {
            var lower = char.ToLowerInvariant(c);

            if ((lower >= 'a' && lower <= 'z') || (lower >= '0' && lower <= '9'))
            {
                sb.Append(lower);
                prevDash = false;
                continue;
            }

            if (!prevDash)
            {
                sb.Append('-');
                prevDash = true;
            }
        }

        return sb.ToString().Trim('-');
    }

    public override IDetails? Details
    {
        get
        {
            EnsureDetails();
            return _details;
        }
        set
        {
            _details = value;
            OnPropertyChanged("Details");
        }
    }

    private void EnsureDetails()
    {
        lock (_lock)
        {
            if (_details is null)
            {
                _details = new Details
                {
                    Title = Title,
                    Body = "Loading description..."
                };

                if (_loadRequested)
                {
                    return;
                }

                _loadRequested = true;
                LoadDetailsAsync();
            }
        }
    }

    private async Task LoadDetailsAsync()
    {
        try
        {
            var issue = await _jiraService.GetIssueAsync(_issueKey).ConfigureAwait(false);
            var description = issue?.Description ?? string.Empty;
            var body = string.IsNullOrWhiteSpace(description) ? "No description." : description;
            UpdateDetailsBody(body);
        }
        catch (Exception)
        {
            UpdateDetailsBody("Failed to load description.");
        }
    }

    private void UpdateDetailsBody(string body)
    {
        
        lock (_lock)
        {
            _details = new Details
            {
                Title = Title,
                Body = body,
            };
        }
        OnPropertyChanged("Details");

    }
}
