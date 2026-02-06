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
            
            return _issues.Select(issue => _issueItemFactory.CreateIssueItem(issue)).ToArray();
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
