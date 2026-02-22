using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Jira.Helpers.Filters
{
    public interface IIssueFilter : IFilter
    {
        IEnumerable<IGrouping<string, JiraIssue>> ApplyGroupingFilter(IEnumerable<JiraIssue> issues);
        string GetGroupDisplayName(IGrouping<string, JiraIssue> grouping);
    }
}
