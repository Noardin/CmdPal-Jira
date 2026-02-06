using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Collections.Generic;
using System.Linq;

namespace Jira.Pages
{
    internal sealed partial class AllProjectsPage : ListPage
    {
        private readonly IJiraService _jiraService;
        private IReadOnlyList<JiraProject> _projects = new List<JiraProject>();
        private object _lock = new object();

        public AllProjectsPage(IJiraService jiraService)
        {
            _jiraService = jiraService;
            BuildProjects();
        }

        public override IListItem[] GetItems()
        {

            return _projects.Select(p => new ListItem()
            {
                Command = new ProjectFilteredIssuesPage(_jiraService),
                Title = p.Name,
            }).ToArray();
        }

        private async void BuildProjects()
        {
            IsLoading = true;
            var projects = await _jiraService.GetAllProjectsAsync();
            lock (_lock)
            {
                _projects = projects;
            }
            IsLoading = false;
        }
    }
}
