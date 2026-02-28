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
    internal sealed class MyIssuesPage : IssuesWithFiltersPage
    {
        private readonly IJiraService _jiraService;
        private readonly IJiraIssueItemFactory _issueItemFactory;
        public override bool ShowDetails => true;
        
        public MyIssuesPage(IJiraService jiraService, IJiraIssueItemFactory issueItemFactory, IIssuePageFilter filters) : base(filters)
        {
            
            _jiraService = jiraService;
            _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
            
        }

        protected override IListItem CreateIssueItem(JiraIssue issue)
        {
            return _issueItemFactory.CreateIssueItem(issue);
        }

        protected override Task<IReadOnlyList<JiraIssue>> GetIssues()
        {
            return _jiraService.GetMyIssuesAsync();
        }
    }
}
