using Jira.Helpers.Filters;
using Jira.Items;
using Jira.Services;
using Microsoft.CommandPalette.Extensions;
using System;

namespace Jira.Pages;

internal sealed class JiraPageFactory : IJiraPageFactory
{
    private readonly IJiraService _jiraService;
    private readonly IJiraIssueItemFactory _issueItemFactory;

    public JiraPageFactory(IJiraService jiraService, IJiraIssueItemFactory issueItemFactory)
    {
        _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
        _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
    }

    public ICommand CreateJiraPage()
    {
        return new JiraPage(_jiraService, this);
    }

    public ICommand CreateMyIssuesPage()
    {
        return new MyIssuesPage(_jiraService, _issueItemFactory, new IssuePageFilters());
    }
}
