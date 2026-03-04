namespace Jira.Helpers.Filters;

internal sealed class PendingReleaseIssuePageFilters : IssuePageFilters
{
    public PendingReleaseIssuePageFilters() : base()
    {
        CurrentFilterId = PullRequestStatusFilter.StaticId;
    }

    private readonly IIssueFilter[] _filters =
    [
        new PullRequestStatusFilter(),
        new ProjectFilter(),
        new EpicFilter(),
        new StatusFilter(),
        new PriorityFilter(),
    ];

    public override IIssueFilter[] GetFilters()
    {
        return _filters;
    }
}
