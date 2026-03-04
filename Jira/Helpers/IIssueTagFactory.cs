using System;
using System.Collections.Generic;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira.Helpers
{
    internal interface IIssueTagFactory
    {
        ITag CreatePriorityTag(string priority, string priorityIconUrl);

        ITag CreateStatusTag(string status);

        ITag[] CreateTags(JiraIssue issue);

        ITag[] CreateTags(JiraIssue issue, JiraPullRequest pullRequest, JiraIssuePullRequestStatus pullRequestStatus);
    }

    internal sealed class IssueTagFactory : IIssueTagFactory
    {
        private static readonly OptionalColor WhiteBackground = CreateColor(255, 255, 255);
        private static readonly OptionalColor BlackText = CreateColor(36, 36, 36);
        private static readonly OptionalColor GrayBackground = CreateColor(227, 232, 238);
        private static readonly OptionalColor GrayText = CreateColor(59, 66, 82);
        private static readonly OptionalColor BlueBackground = CreateColor(191, 219, 254);
        private static readonly OptionalColor BlueText = CreateColor(30, 64, 175);
        private static readonly OptionalColor GreenBackground = CreateColor(187, 247, 208);
        private static readonly OptionalColor GreenText = CreateColor(21, 128, 61);
        private static readonly OptionalColor AmberBackground = CreateColor(254, 243, 199);
        private static readonly OptionalColor AmberText = CreateColor(146, 64, 14);
        private static readonly OptionalColor RedBackground = CreateColor(254, 226, 226);
        private static readonly OptionalColor RedText = CreateColor(153, 27, 27);

        public ITag CreatePriorityTag(string priority, string priorityIconUrl)
        {
            var tag = new Tag
            {
                Text = priority ?? string.Empty,
                Background = WhiteBackground,
                Foreground = BlackText,
                ToolTip = string.IsNullOrWhiteSpace(priority) ? string.Empty : "Priority",
            };

            if (!string.IsNullOrWhiteSpace(priorityIconUrl))
            {
                tag.Icon = new IconInfo(priorityIconUrl);
            }

            return tag;
        }

        public ITag CreateStatusTag(string status)
        {
            var (background, foreground) = GetStatusColors(status);
            return new Tag
            {
                Text = status ?? string.Empty,
                Background = background,
                Foreground = foreground,
                ToolTip = string.IsNullOrWhiteSpace(status) ? string.Empty : "Status",
            };
        }

        public ITag[] CreateTags(JiraIssue issue)
        {
            ArgumentNullException.ThrowIfNull(issue);

            var tags = new List<ITag>(2);
            if (!string.IsNullOrWhiteSpace(issue.Priority))
            {
                tags.Add(CreatePriorityTag(issue.Priority, issue.PriorityIconUrl));
            }

            if (!string.IsNullOrWhiteSpace(issue.Status))
            {
                tags.Add(CreateStatusTag(issue.Status));
            }

            return tags.ToArray();
        }

        private static (OptionalColor Background, OptionalColor Foreground) GetStatusColors(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return (GrayBackground, GrayText);
            }

            var normalized = status.Trim().ToLowerInvariant();
            if (normalized.Contains("done") || normalized.Contains("closed") || normalized.Contains("resolved"))
            {
                return (GreenBackground, GreenText);
            }

            if (normalized.Contains("progress") || normalized.Contains("doing"))
            {
                return (BlueBackground, BlueText);
            }

            if (normalized.Contains("blocked"))
            {
                return (RedBackground, RedText);
            }

            if (normalized.Contains("review") || normalized.Contains("qa") || normalized.Contains("testing"))
            {
                return (AmberBackground, AmberText);
            }

            if (normalized.Contains("to do") || normalized.Contains("todo") || normalized.Contains("open") || normalized.Contains("backlog"))
            {
                return (GrayBackground, GrayText);
            }

            return (GrayBackground, GrayText);
        }

        private static OptionalColor CreateColor(byte r, byte g, byte b)
        {
            return new OptionalColor
            {
                HasValue = true,
                Color = new Color
                {
                    R = r,
                    G = g,
                    B = b,
                    A = 255,
                },
            };
        }

        public ITag[] CreateTags(JiraIssue issue, JiraPullRequest pullRequest, JiraIssuePullRequestStatus pullRequestStatus)
        {
            ArgumentNullException.ThrowIfNull(issue);
            ArgumentNullException.ThrowIfNull(pullRequest);

            var tags = new List<ITag>();
            tags.AddRange(CreateTags(issue));
            var pullRequestStatusTag = CreatePullRequestStatusTag(pullRequestStatus);
            if (pullRequestStatusTag is not null)
            {
                tags.Add(pullRequestStatusTag);
            }

            if (pullRequest.Reviewers is not null)
            {
                foreach (var reviewer in pullRequest.Reviewers)
                {
                    var (icon, background, foreground, tooltip) = GetReviewerTagPresentation(reviewer);
                    var tag = new Tag
                    {
                        Text = reviewer.Name ?? string.Empty,
                        Background = background,
                        Foreground = foreground,
                        ToolTip = tooltip,
                        Icon = new IconInfo(icon),
                    };

                    tags.Add(tag);
                }
            }
            
            return tags.ToArray();
        }

        private static ITag? CreatePullRequestStatusTag(JiraIssuePullRequestStatus pullRequestStatus)
        {
            var (text, background, foreground) = pullRequestStatus switch
            {
                JiraIssuePullRequestStatus.Deployed => ("🔀 Deployed", GreenBackground, GreenText),
                JiraIssuePullRequestStatus.WaitingDeploy => ("🔀 Waiting deploy", BlueBackground, BlueText),
                JiraIssuePullRequestStatus.ChangeRequested => ("🔀 Changes requested", RedBackground, RedText),
                JiraIssuePullRequestStatus.ReadyToMerge => ("🔀 Ready to merge", GreenBackground, GreenText),
                JiraIssuePullRequestStatus.WaitingReview => ("🔀 Waiting review", AmberBackground, AmberText),
                JiraIssuePullRequestStatus.Error => ("🔀 Error", RedBackground, RedText),
                _ => (string.Empty, GrayBackground, GrayText),
            };

            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            return new Tag
            {
                Text = text,
                Background = background,
                Foreground = foreground,
                ToolTip = "Pull request status",
            };
        }

        private static (string Icon, OptionalColor Background, OptionalColor Foreground, string ToolTip) GetReviewerTagPresentation(JiraPullRequestReviewer reviewer)
        {
            var status = reviewer.Status?.Trim() ?? string.Empty;

            if (reviewer.Approved || status.Equals("APPROVED", StringComparison.OrdinalIgnoreCase))
            {
                return ("✅", GreenBackground, GreenText, "Approved");
            }

            if (status.Equals("CHANGES_REQUESTED", StringComparison.OrdinalIgnoreCase)
                || status.Equals("NEEDS_WORK", StringComparison.OrdinalIgnoreCase))
            {
                return ("⚠️", RedBackground, RedText, "Changes requested");
            }

            if (status.Equals("DECLINED", StringComparison.OrdinalIgnoreCase)
                || status.Equals("REJECTED", StringComparison.OrdinalIgnoreCase))
            {
                return ("❌", RedBackground, RedText, "Rejected");
            }

            if (status.Length > 0)
            {
                return ("⏳", GrayBackground, GrayText, status);
            }

            return ("⏳", GrayBackground, GrayText, "Review pending");
        }
    }
}
