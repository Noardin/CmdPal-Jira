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
    internal class MyIssuesPage : ListPage
    {
        private readonly IJiraService _jiraService;
        private readonly IIssueTagFactory _tagFactory;
        private readonly IOpenCodeService _openCodeService;
        private IReadOnlyList<JiraIssue> _issues = new List<JiraIssue>();
        private object _lock = new object();
        public override bool ShowDetails => true;
        
        public MyIssuesPage(IJiraService jiraService, IIssueTagFactory tagFactory, IOpenCodeService openCodeService)
        {
            _jiraService = jiraService;
            _tagFactory = tagFactory ?? throw new ArgumentNullException(nameof(tagFactory));
            _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
            BuildProjects();
        }

        public override IListItem[] GetItems()
        {

            return _issues.Select(issue => new JiraIssueListItem(issue, _jiraService, _openCodeService, _tagFactory)).ToArray();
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
