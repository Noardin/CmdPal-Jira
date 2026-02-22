namespace Jira.Helpers.Filters
{
    public class IssuePageFilters : Microsoft.CommandPalette.Extensions.Toolkit.Filters, IIssuePageFilter
    {
        public IssuePageFilters()
        {
            CurrentFilterId = PriorityFilter.staticId;
        }
        public override IIssueFilter[] GetFilters()
        {
            return [
                new ProjectFilter(),
                new EpicFilter(),
                new StatusFilter(),
                new PriorityFilter()
            ];
        }
    }
}
