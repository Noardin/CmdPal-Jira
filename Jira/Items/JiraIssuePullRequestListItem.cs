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
        private readonly bool _isApproved;

        public JiraIssuePullRequestListItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, bool issueApproved, IJiraService jiraService, IIssueTagFactory tagFactory)
        {
            ArgumentNullException.ThrowIfNull(issue);

            _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
            _isApproved = issueApproved;
            Title = issue.Summary;
            Subtitle = issue.Key;
            Tags = BuildTags(issue, issuePullRequests, tagFactory);
            Icon = GetStatusIcon(issue, issuePullRequests, _isApproved);
            Command = new OpenUrlCommand(issue.BrowseUrl);
        }

        private static ITag[] BuildTags(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, IIssueTagFactory tagFactory)
        {
            if ((issuePullRequests.Count > 0 && issuePullRequests[0] == null) || tagFactory == null) return [];

            if (issuePullRequests.Count <= 0) return tagFactory.CreateTags(issue);
            return tagFactory.CreateTags(issue, issuePullRequests[0]);

        }

        private static IIconInfo? GetStatusIcon(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests, bool isApproved)
        {
            if (issuePullRequests is null || issuePullRequests.Count == 0)
            {
                return null;
            }

            var anyOpen = issuePullRequests.Any(pr => pr is not null && IsOpen(pr.Status));
            var allMerged = issuePullRequests.All(pr => pr is not null && IsMerged(pr.Status));

            var issueStatus = issue.Status?.Trim() ?? string.Empty;
            var issueClosed = IsIssueStatus(issueStatus, "Closed");
            var issueResolved = IsIssueStatus(issueStatus, "Resolved");
            var issueUnderReview = IsIssueStatus(issueStatus, "Under review");
            var anyChangesRequested = HasChangesRequested(issuePullRequests);

            if (issueClosed && allMerged)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusDeployed.svg");
            }

            if (issueResolved && allMerged)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusWaitingDeploy.svg");
            }

            if (issueUnderReview && anyChangesRequested)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusChangeRequested.svg");
            }

            if (issueUnderReview && isApproved && !allMerged)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusReadyMerge.svg");
            }

            if (issueUnderReview && anyOpen)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusWaitingReview.svg");
            }

            if (!issueUnderReview && anyOpen)
            {
                return IconHelpers.FromRelativePath("Assets\\StatusError.svg");
            }

            return null;
        }

        private static bool IsIssueStatus(string status, string expected)
        {
            return string.Equals(status, expected, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsOpen(string status)
        {
            return IsPullRequestStatus(status, "OPEN") || IsPullRequestStatus(status, "OPENED");
        }

        private static bool IsMerged(string status)
        {
            return IsPullRequestStatus(status, "MERGED");
        }

        private static bool IsPullRequestStatus(string? status, string expected)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return false;
            }

            return string.Equals(status.Trim(), expected, StringComparison.OrdinalIgnoreCase);
        }

        private static bool HasChangesRequested(IReadOnlyList<JiraPullRequest> issuePullRequests)
        {
            foreach (var pullRequest in issuePullRequests)
            {
                if (pullRequest?.Reviewers is null || pullRequest.Reviewers.Count == 0)
                {
                    continue;
                }

                foreach (var reviewer in pullRequest.Reviewers)
                {
                    var status = reviewer?.Status?.Trim();
                    if (string.IsNullOrWhiteSpace(status))
                    {
                        continue;
                    }

                    if (IsReviewerStatus(status, "CHANGES_REQUESTED")
                        || IsReviewerStatus(status, "DECLINED")
                        || IsReviewerStatus(status, "REJECTED"))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsReviewerStatus(string status, string expected)
        {
            return string.Equals(status, expected, StringComparison.OrdinalIgnoreCase);
        }
    }
}
