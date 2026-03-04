using Jira.Helpers.Filters;
using Jira.Items;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using System;

namespace Jira.Pages;

internal sealed class JiraPageFactory : IJiraPageFactory
{
    private readonly IJiraService _jiraService;
    private readonly IJiraIssueItemFactory _issueItemFactory;
    private readonly IJiraIssueApprovalEvaluator _issueApprovalEvaluator;

    public JiraPageFactory(IJiraService jiraService, IJiraIssueItemFactory issueItemFactory, IJiraIssueApprovalEvaluator issueApprovalEvaluator)
    {
        _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
        _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
        _issueApprovalEvaluator = issueApprovalEvaluator ?? throw new ArgumentNullException(nameof(issueApprovalEvaluator));
    }

    public ICommand CreateJiraPage()
    {
        return new JiraPage(this);
    }

    public ICommand CreateMyIssuesPage()
    {
        return new MyIssuesPage(_jiraService, _issueItemFactory, new IssuePageFilters());
    }

    public ICommand CreatePendingReleaseIssuesPage()
    {
        return new MyPendingReleaseIssuesPage(_jiraService, _issueItemFactory, new PendingReleaseIssuePageFilters(), _issueApprovalEvaluator);
    }

    public ICommand CreateProjectsPage()
    {
        return new AllProjectsPage(_jiraService);
    }
}
