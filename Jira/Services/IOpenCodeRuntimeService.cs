namespace Jira.Services;

internal interface IOpenCodeRuntimeService
{
    bool IsAvailable { get; }

    void Initialize();
}
