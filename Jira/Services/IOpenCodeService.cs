using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Jira.Services.Models;

namespace Jira.Services;

internal interface IOpenCodeService
{
    Task<IReadOnlyList<OpenCodeProject>> GetProjectsAsync(CancellationToken cancellationToken = default);

    Task<string> CreateSessionForIssueAsync(string issueKey, string issueSummary, string projectWorktree, CancellationToken cancellationToken = default);
}
