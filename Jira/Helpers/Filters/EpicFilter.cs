using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Collections.Generic;
using System.Linq;
using Windows.Foundation;

namespace Jira.Helpers.Filters
{
    public partial class EpicFilter : IIssueFilter
    {
        public IIconInfo Icon => new IconInfo(string.Empty);

        public static string staticId => "IssueFilter-epic";

        public string Id => staticId;

        public string Name => "Epic filter";

        public event TypedEventHandler<object, IPropChangedEventArgs> PropChanged;

        IEnumerable<IGrouping<string, JiraIssue>> IIssueFilter.ApplyGroupingFilter(IEnumerable<JiraIssue> issues)
        {
            return issues
                .GroupBy(issue => issue.EpicIssue?.Key ?? "None")
                .OrderBy(group => group.Key == "None")
                .ThenBy(group => group.Key);
        }

        string IIssueFilter.GetGroupDisplayName(IGrouping<string, JiraIssue> grouping)
        {
            return grouping.First().EpicIssue?.DisplayName ?? "No Epic";
        }
    }
}
