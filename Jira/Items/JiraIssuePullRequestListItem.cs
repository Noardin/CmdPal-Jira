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

        public JiraIssuePullRequestListItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, JiraIssuePullRequestStatus issuePullRequestStatus, IJiraService jiraService, IIssueTagFactory tagFactory)
        {
            ArgumentNullException.ThrowIfNull(issue);

            _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
            Title = issue.Summary;
            Subtitle = issue.Key;
            Tags = BuildTags(issue, issuePullRequests, issuePullRequestStatus, tagFactory);
            Icon = GetStatusIcon(issuePullRequestStatus);
            Command = new OpenUrlCommand(issue.BrowseUrl);
        }

        private static ITag[] BuildTags(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, JiraIssuePullRequestStatus issuePullRequestStatus, IIssueTagFactory tagFactory)
        {
            if ((issuePullRequests.Count > 0 && issuePullRequests[0] == null) || tagFactory == null) return [];

            if (issuePullRequests.Count <= 0) return tagFactory.CreateTags(issue);
            return tagFactory.CreateTags(issue, issuePullRequests[0], issuePullRequestStatus);

        }

        private static IIconInfo? GetStatusIcon(JiraIssuePullRequestStatus status)
        {
            return status switch
            {
                JiraIssuePullRequestStatus.Deployed => IconHelpers.FromRelativePath("Assets\\StatusDeployed.svg"),
                JiraIssuePullRequestStatus.WaitingDeploy => IconHelpers.FromRelativePath("Assets\\StatusWaitingDeploy.svg"),
                JiraIssuePullRequestStatus.ChangeRequested => IconHelpers.FromRelativePath("Assets\\StatusChangeRequested.svg"),
                JiraIssuePullRequestStatus.ReadyToMerge => IconHelpers.FromRelativePath("Assets\\StatusReadyMerge.svg"),
                JiraIssuePullRequestStatus.WaitingReview => IconHelpers.FromRelativePath("Assets\\StatusWaitingReview.svg"),
                JiraIssuePullRequestStatus.Error => IconHelpers.FromRelativePath("Assets\\StatusError.svg"),
                _ => null,
            };
        }
    }
}
