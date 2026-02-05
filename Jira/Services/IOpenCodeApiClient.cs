using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Jira.Services.Models;

namespace Jira.Services;

internal interface IOpenCodeApiClient
{
    Task<IReadOnlyList<OpenCodeProject>> GetProjectsAsync(CancellationToken cancellationToken = default);

    Task<string> CreateSessionAsync(string title, string projectWorktree, CancellationToken cancellationToken = default);

    Task SendTextMessageAsync(string sessionId, string agent, string text, string projectWorktree, CancellationToken cancellationToken = default);

    Task<string> CreateShareUrlAsync(string sessionId, CancellationToken cancellationToken = default);
}
