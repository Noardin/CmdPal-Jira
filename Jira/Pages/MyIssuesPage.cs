using Jira.Helpers.Filters;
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
        private IIssuePageFilter _issueFilters;
        public override bool ShowDetails => true;
        
        public MyIssuesPage(IJiraService jiraService, IJiraIssueItemFactory issueItemFactory, IIssuePageFilter filters)
        {
            _jiraService = jiraService;
            _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
            _issueFilters = filters;
            Filters = filters;
            
            filters.PropChanged += Filters_PropChanged;
            BuildProjects();
        }

        private void Filters_PropChanged(object sender, IPropChangedEventArgs args) => RaiseItemsChanged();

        public override IListItem[] GetItems()
        {
            var currentFilter = _issueFilters.GetFilters().First(filter => filter.Id == _issueFilters.CurrentFilterId);
            return currentFilter == null ? 
                _issues.Select(_issueItemFactory.CreateIssueItem).ToArray()
                : 
                GetItemsWithFilter(currentFilter);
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

        private IListItem[] GetItemsWithFilter(IIssueFilter filter)
        {
            var issueGroups = filter.ApplyGroupingFilter(_issues);
            var separatedItems = issueGroups.SelectMany(group => {
                var items = group.Select(_issueItemFactory.CreateIssueItem);
                var title = filter.GetGroupDisplayName(group);
                return new Section(title, [.. items]);
            });
            return [.. separatedItems];
        }
    }
}
