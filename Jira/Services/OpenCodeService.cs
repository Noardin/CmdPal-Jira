using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Jira.Helpers;
using Jira.Services.ApiClients;
using Jira.Services.Models;

namespace Jira.Services;

internal sealed class OpenCodeService : IOpenCodeService
{
    private readonly IOpenCodeApiClient _apiClient;
    private readonly ISettingsOptions _settings;

    public OpenCodeService(IOpenCodeApiClient apiClient, ISettingsOptions settings)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public Task<IReadOnlyList<OpenCodeProject>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return _apiClient.GetProjectsAsync(cancellationToken);
    }

    public async Task<string> CreateSessionForIssueAsync(string issueKey, string issueSummary, string projectWorktree, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
        {
            throw new ArgumentException("Issue key is required.", nameof(issueKey));
        }

        if (string.IsNullOrWhiteSpace(projectWorktree))
        {
            throw new ArgumentException("Project worktree is required.", nameof(projectWorktree));
        }

        var agent = _settings.OpenCodeAgent?.Trim();
        if (string.IsNullOrWhiteSpace(agent))
        {
            throw new InvalidOperationException("OpenCode agent must be configured.");
        }

        var title = string.IsNullOrWhiteSpace(issueSummary) ? issueKey : $"{issueKey}: {issueSummary}";

        var sessionId = await _apiClient.CreateSessionAsync(title, projectWorktree, cancellationToken).ConfigureAwait(false);
        await _apiClient.SendTextMessageAsync(sessionId, agent, issueKey, projectWorktree, cancellationToken).ConfigureAwait(false);
        return _apiClient.CreateSessionUrl(sessionId, projectWorktree);
    }
}
