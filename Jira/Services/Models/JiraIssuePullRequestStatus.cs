namespace Jira.Services.Models;

public enum JiraIssuePullRequestStatus
{
    None = 0,
    Deployed = 1,
    WaitingDeploy = 2,
    ChangeRequested = 3,
    ReadyToMerge = 4,
    WaitingReview = 5,
    Error = 6
}
