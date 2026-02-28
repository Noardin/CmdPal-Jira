using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Jira.Helpers;

namespace Jira.Services.ApiClients;

internal sealed class JiraAuthHandler : DelegatingHandler
{
    private readonly ISettingsOptions _settings;

    public JiraAuthHandler(ISettingsOptions settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var email = _settings.JiraEmail?.Trim();
        var apiToken = _settings.JiraAPIkey?.Trim();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(apiToken))
        {
            throw new InvalidOperationException("Jira email and API token must be configured.");
        }

        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{apiToken}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);
        request.Headers.Accept.Clear();
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.UserAgent.ParseAdd("CmdPal-Jira-Extension/1.0");

        return base.SendAsync(request, cancellationToken);
    }
}
