using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using System.Collections.Generic;

namespace Jira.Items;

internal interface IJiraIssueItemFactory
{
    IListItem CreateIssueItem(JiraIssue issue);

    IListItem CreatePRIssueItem(JiraIssue issue, IReadOnlyList<JiraPullRequest> issuePullRequests);
}
