using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Collections.Generic;
using System.Linq;
using Windows.Foundation;

namespace Jira.Helpers.Filters
{
    public class PriorityFilter : IIssueFilter
    {
        public IIconInfo Icon => new IconInfo(string.Empty);

        public static string staticId = "IssueFilter-priority";

        public string Id => staticId;

        public string Name => "Priority grouping";

        public event TypedEventHandler<object, IPropChangedEventArgs> PropChanged;

        public IEnumerable<IGrouping<string, JiraIssue>> ApplyGroupingFilter(IEnumerable<JiraIssue> issues)
        {
            return issues
               .GroupBy(issue => issue.Priority)
               .OrderBy(group => group.Key);
        }

        public string GetGroupDisplayName(IGrouping<string, JiraIssue> grouping)
        {
            return grouping.Key;
        }
    }
}
