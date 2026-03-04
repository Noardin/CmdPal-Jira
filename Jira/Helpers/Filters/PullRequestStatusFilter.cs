using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.Foundation;

namespace Jira.Helpers.Filters;

internal sealed class PullRequestStatusFilter : IIssueFilter
{
    public IIconInfo Icon => new IconInfo(string.Empty);

    public static string StaticId => "IssueFilter-pullRequestStatus";

    public string Id => StaticId;

    public string Name => "PR status grouping";

    public event TypedEventHandler<object, IPropChangedEventArgs> PropChanged;

    private readonly static JiraIssuePullRequestStatus[] order = [
        JiraIssuePullRequestStatus.ReadyToMerge,
        JiraIssuePullRequestStatus.ChangeRequested,
        JiraIssuePullRequestStatus.WaitingReview,
        JiraIssuePullRequestStatus.WaitingDeploy,
        JiraIssuePullRequestStatus.Deployed,
        JiraIssuePullRequestStatus.Error,
        JiraIssuePullRequestStatus.None
    ];

    public IEnumerable<IGrouping<string, JiraIssue>> ApplyGroupingFilter(IEnumerable<JiraIssue> issues)
    {
        return issues
            .GroupBy(issue => issue.PullRequestStatus.ToString())
            .OrderBy(group => Array.IndexOf(order, ParseStatus(group.Key)));
    }

    public string GetGroupDisplayName(IGrouping<string, JiraIssue> grouping)
    {
        return ParseStatus(grouping.Key) switch
        {
            JiraIssuePullRequestStatus.Deployed => "Deployed",
            JiraIssuePullRequestStatus.WaitingDeploy => "Waiting deploy",
            JiraIssuePullRequestStatus.ChangeRequested => "Changes requested",
            JiraIssuePullRequestStatus.ReadyToMerge => "Ready to merge",
            JiraIssuePullRequestStatus.WaitingReview => "Waiting review",
            JiraIssuePullRequestStatus.Error => "Error",
            _ => "No PR status",
        };
    }

    private static JiraIssuePullRequestStatus ParseStatus(string status)
    {
        return Enum.TryParse<JiraIssuePullRequestStatus>(status, true, out var parsed)
            ? parsed
            : JiraIssuePullRequestStatus.None;
    }
}
