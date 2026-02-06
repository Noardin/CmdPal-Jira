using System;
using Jira.Helpers;

namespace Jira.Services.Mappers;

internal sealed class JiraIssueBrowseUrlBuilder : IJiraIssueBrowseUrlBuilder
{
    private readonly ISettingsOptions _settings;

    public JiraIssueBrowseUrlBuilder(ISettingsOptions settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public string Build(string issueKey)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
        {
            return string.Empty;
        }

        if (!TryGetNormalizedBaseUri(out var normalizedBase))
        {
            return string.Empty;
        }

        return new Uri(normalizedBase, $"browse/{Uri.EscapeDataString(issueKey)}").ToString();
    }

    private bool TryGetNormalizedBaseUri(out Uri normalizedBaseUri)
    {
        normalizedBaseUri = default!;

        var baseUrl = _settings.JiraBaseUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
        {
            return false;
        }

        normalizedBaseUri = new Uri(baseUri.ToString().TrimEnd('/') + "/", UriKind.Absolute);
        return true;
    }
}
