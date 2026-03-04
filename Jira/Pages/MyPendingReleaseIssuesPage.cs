using Jira.Helpers.Filters;
using Jira.Items;
using Jira.Services;
using Jira.Services.Models;
using Microsoft.CommandPalette.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Jira.Pages
{
    internal sealed partial class MyPendingReleaseIssuesPage : IssuesWithFiltersPage
    {
        private readonly IJiraService _jiraService;
        private readonly IJiraIssueItemFactory _issueItemFactory;
        private readonly IJiraIssueApprovalEvaluator _issueApprovalEvaluator;
        // issue.Id -> List<JiraPullRequest>
        private IReadOnlyDictionary<string, IReadOnlyList<JiraPullRequest>> _issuesPullRequestsMap = new Dictionary<string, IReadOnlyList<JiraPullRequest>>();
        public override bool ShowDetails => true;

        public MyPendingReleaseIssuesPage(
            IJiraService jiraService,
            IJiraIssueItemFactory issueItemFactory,
            IIssuePageFilter filters,
            IJiraIssueApprovalEvaluator issueApprovalEvaluator) : base(filters)
        {

            _jiraService = jiraService;
            _issueItemFactory = issueItemFactory ?? throw new ArgumentNullException(nameof(issueItemFactory));
            _issueApprovalEvaluator = issueApprovalEvaluator ?? throw new ArgumentNullException(nameof(issueApprovalEvaluator));
            Initialize();

        }

        protected override IListItem CreateIssueItem(JiraIssue issue)
        {
            if (!_issuesPullRequestsMap.TryGetValue(issue.Id, out var pullRequests))
            {
                pullRequests = new List<JiraPullRequest>();
            }
            return _issueItemFactory.CreatePRIssueItem(issue, pullRequests);
        }

        protected override async Task<IReadOnlyList<JiraIssue>> GetIssues()
        {
            var issues = await _jiraService.GetIssuesPendingReleaseAsync();

            //build a pull request
            Dictionary<string, IReadOnlyList<JiraPullRequest>> pullRequestsMap = new Dictionary<string, IReadOnlyList<JiraPullRequest>>();

            var pullRequestsData = await Task.WhenAll(issues.Select(GetIssuePullRequests));

            foreach (var pullRequest in pullRequestsData)
            {
                pullRequestsMap.Add(pullRequest.Item1, pullRequest.Item2);
            }

            foreach (var issue in issues)
            {
                if (!pullRequestsMap.TryGetValue(issue.Id, out var issuePullRequests))
                {
                    issue.PullRequestStatus = JiraIssuePullRequestStatus.None;
                    continue;
                }

                issue.PullRequestStatus = _issueApprovalEvaluator.GetStatus(issue, issuePullRequests);
            }

            //refresh current pullrequests with newly built map
            _issuesPullRequestsMap = pullRequestsMap;

            return issues.Where(issue => issue.PullRequestStatus is not JiraIssuePullRequestStatus.None).ToList();
        }

        private async Task<(string, IReadOnlyList<JiraPullRequest>)> GetIssuePullRequests(JiraIssue issue)
        {
            if (issue.Id == null) throw new ArgumentNullException(nameof(issue));
            if (issue.DevelopmentApplicationType == JiraDevelopmentApplicationType.None) return (issue.Id, new List<JiraPullRequest>()); 
            var pullRequest = await _jiraService.GetIssuePullRequestsAsync(issue.Id, issue.DevelopmentApplicationType);

            return (issue.Id, pullRequest);
        }
    }
}
