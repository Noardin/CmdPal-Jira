using Jira.Helpers;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Jira.Items
{
    internal partial class JiraIssuePullRequestListItem : ListItem
    {
        private readonly IJiraService _jiraService;
        private readonly string _issueKey;
        private readonly IReadOnlyList<JiraPullRequest> _pullRequests;

        public JiraIssuePullRequestListItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, IJiraService jiraService, IIssueTagFactory tagFactory)
        {
            ArgumentNullException.ThrowIfNull(issue);

            _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
            _issueKey = issue.Key;
            _pullRequests = issuePullRequests;
            Title = issue.Summary;
            Subtitle = issue.Key;
            Tags = tagFactory?.CreateTags(issue) ?? [];
            Command = new OpenUrlCommand(issue.BrowseUrl);
        }
    }
}
