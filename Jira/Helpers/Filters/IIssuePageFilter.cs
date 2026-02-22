using Microsoft.CommandPalette.Extensions;

namespace Jira.Helpers.Filters
{
    public interface IIssuePageFilter : IFilters, INotifyPropChanged
    {
        new IIssueFilter[] GetFilters();
    }
}
