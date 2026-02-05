using Jira.Services;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira.Pages
{
    internal class ProjectFilteredIssuesPage(IJiraService jiraService) : ListPage
    {
        private readonly IJiraService _jiraService = jiraService;
    }
}
