using System;
using System.Collections.Generic;
using Jira.Helpers;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;

namespace Jira.Items;

internal sealed class JiraIssueItemFactory : IJiraIssueItemFactory
{
    private readonly IJiraService _jiraService;
    private readonly IOpenCodeService _openCodeService;
    private readonly IIssueTagFactory _tagFactory;
    private readonly IOpenCodeRuntimeService _openCodeRuntimeService;
    private readonly IJiraIssueApprovalEvaluator _issueApprovalEvaluator;

    public JiraIssueItemFactory(
        IJiraService jiraService,
        IOpenCodeService openCodeService,
        IIssueTagFactory tagFactory,
        IOpenCodeRuntimeService openCodeRuntimeService,
        IJiraIssueApprovalEvaluator jiraIssueApprovalEvaluator
        )
    {
        _jiraService = jiraService ?? throw new ArgumentNullException(nameof(jiraService));
        _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
        _tagFactory = tagFactory ?? throw new ArgumentNullException(nameof(tagFactory));
        _openCodeRuntimeService = openCodeRuntimeService ?? throw new ArgumentNullException(nameof(openCodeRuntimeService));
        _issueApprovalEvaluator = jiraIssueApprovalEvaluator ?? throw new ArgumentNullException(nameof(jiraIssueApprovalEvaluator));
    }

    public IListItem CreateIssueItem(JiraIssue issue)
    {
        return new JiraIssueListItem(issue, _jiraService, _openCodeService, _tagFactory, _openCodeRuntimeService.IsAvailable);
    }

    public IListItem CreatePRIssueItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests)
    {
        return new JiraIssuePullRequestListItem(issue, issuePullRequests, _issueApprovalEvaluator.IsApproved(issue, issuePullRequests), _jiraService, _tagFactory);
    }
}
