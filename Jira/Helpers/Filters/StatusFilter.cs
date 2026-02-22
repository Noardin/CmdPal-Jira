using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Collections.Generic;
using System.Linq;
using Windows.Foundation;

namespace Jira.Helpers.Filters
{
    internal class StatusFilter : IIssueFilter
    {
        public IIconInfo Icon => new IconInfo(string.Empty);

        public static string staticId => "IssueFilter-status";
        public string Id => staticId;

        public string Name => "Status grouping";

        public event TypedEventHandler<object, IPropChangedEventArgs> PropChanged;

        public IEnumerable<IGrouping<string, JiraIssue>> ApplyGroupingFilter(IEnumerable<JiraIssue> issues)
        {
            return issues
                .GroupBy(issue => issue.Status)
                .OrderBy(group => group.Key);
        }

        string IIssueFilter.GetGroupDisplayName(IGrouping<string, JiraIssue> grouping)
        {
            return grouping.Key;
        }
    }
}
