using Microsoft.CommandPalette.Extensions;

namespace Jira.Pages;

internal interface IJiraPageFactory
{
    ICommand CreateJiraPage();

    ICommand CreateMyIssuesPage();
}
