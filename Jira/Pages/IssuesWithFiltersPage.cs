using Jira.Helpers.Filters;
using Jira.Items;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Jira.Pages
{
    internal abstract class IssuesWithFiltersPage : ListPage
    {
        private IReadOnlyList<JiraIssue> _issues = new List<JiraIssue>();
        private object _lock = new object();
        private IIssuePageFilter _issueFilters;

        public IssuesWithFiltersPage(IIssuePageFilter filters)
        {
            _issueFilters = filters;
            Filters = filters;

            filters.PropChanged += Filters_PropChanged;
        }

        protected void Initialize()
        {
            BuildIssues();
        }
        private void Filters_PropChanged(object sender, IPropChangedEventArgs args) => RaiseItemsChanged();

        protected abstract IListItem CreateIssueItem(JiraIssue issue);
        
        public sealed override IListItem[] GetItems()
        {
            var currentFilter = _issueFilters.GetFilters().First(filter => filter.Id == _issueFilters.CurrentFilterId);
            return currentFilter == null ?
                _issues.Select(CreateIssueItem).ToArray()
                :
                GetItemsWithFilter(currentFilter);
        }

        protected abstract Task<IReadOnlyList<JiraIssue>> GetIssues();

        private async void BuildIssues()
        {
            IsLoading = true;
            var issues = await GetIssues();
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
                var items = group.Select(CreateIssueItem);
                var title = filter.GetGroupDisplayName(group);
                return new Section(title, [.. items]);
            });
            return [.. separatedItems];
        }
    }
}
