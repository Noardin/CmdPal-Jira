namespace Jira.Services.Mappers;

internal interface IJiraIssueBrowseUrlBuilder
{
    string Build(string issueKey);
}
