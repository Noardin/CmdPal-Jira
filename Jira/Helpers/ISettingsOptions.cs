namespace Jira.Helpers
{
    internal interface ISettingsOptions
    {
        string JiraAPIkey { get; }
        string JiraBaseUrl { get; }
        string JiraEmail { get; }

        string OpenCodeAgent { get; }
        string OpenCodeServerHost { get; }
        string OpenCodeServerPort { get; }
    }
}
