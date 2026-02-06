using Jira.Helpers;
using Jira.Items;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Jira.Pages
{
    internal sealed class MyIssuesPage : ListPage
    {
        private readonly IJiraService _jiraService;
        private readonly IJiraIssueItemFactory _issueItemFactory;
        private IReadOnlyList<JiraIssue> _issues = new List<JiraIssue>();
        private object _lock = new object();
        public override bool ShowDetails => true;
        
        public MyIssuesPage(IJiraService jiraService, IJiraIssueItemFactory issueItemFactory)
        {
            _jiraService = jiraService;
            _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
            BuildProjects();
        }

        public override IListItem[] GetItems()
        {
            var issueGroups = _issues.GroupBy(issue => issue.EpicIssue?.Key ?? "None").OrderBy(group => group.Key == "None").ThenBy(group => group.Key);
            var separatedItems = issueGroups.SelectMany(group => {
                var items = group.Select(_issueItemFactory.CreateIssueItem);
                var title = group.First().EpicIssue?.DisplayName ?? "No Epic";
                return new Section( title, [.. items]);
            });
            return [.. separatedItems];
        }

        private async void BuildProjects()
        {
            IsLoading = true;
            var issues = await _jiraService.GetMyIssuesAsync();
            lock (_lock)
            {
                _issues = issues;
            }
            IsLoading = false;
        }
    }
}
