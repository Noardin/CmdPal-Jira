using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;

namespace Jira.Items;

internal interface IJiraIssueItemFactory
{
    IListItem CreateIssueItem(JiraIssue issue);
}
