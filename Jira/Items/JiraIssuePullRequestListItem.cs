using Jira.Helpers;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;

namespace Jira.Items
{
    internal partial class JiraIssuePullRequestListItem : ListItem
    {
        private readonly IJiraService _jiraService;
        private readonly bool _isApproved;

        public JiraIssuePullRequestListItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, bool issueApproved, IJiraService jiraService, IIssueTagFactory tagFactory)
        {
            ArgumentNullException.ThrowIfNull(issue);

            _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
            _isApproved = issueApproved;
            Title = issue.Summary;
            Subtitle = issue.Key;
            Tags = BuildTags(issue, issuePullRequests, tagFactory);
            Command = new OpenUrlCommand(issue.BrowseUrl);
        }

        private static ITag[] BuildTags(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, IIssueTagFactory tagFactory)
        {
            if ((issuePullRequests.Count > 0 && issuePullRequests[0] == null) || tagFactory == null) return [];

            if (issuePullRequests.Count <= 0) return tagFactory.CreateTags(issue);
            return tagFactory.CreateTags(issue, issuePullRequests[0]);

        }

    }
}
