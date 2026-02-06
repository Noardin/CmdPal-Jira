// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira.Helpers;

internal sealed class SettingsManager : JsonSettingsManager, ISettingsOptions
{
    private const string Namespace = "jiraTickets";

    private static string Namespaced(string propertyName) => $"{Namespace}.{propertyName}";

    private readonly TextSetting _jiraAPIkey = new(Namespaced(nameof(JiraAPIkey)), "Jira API token", "Jira API token", "");
    private readonly TextSetting _jiraBaseUrl = new(Namespaced(nameof(JiraBaseUrl)), "Jira base URL", "Jira base URL", "");
    private readonly TextSetting _jiraEmail = new(Namespaced(nameof(JiraEmail)), "Jira user email", "Jira user email", "");

    private readonly TextSetting _openCodeAgent = new(Namespaced(nameof(OpenCodeAgent)), "OpenCode agent", "OpenCode agent", "");
    private readonly TextSetting _openCodeServerHost = new(Namespaced(nameof(OpenCodeServerHost)), "OpenCode server host", "OpenCode server host", "127.0.0.1");
    private readonly TextSetting _openCodeServerPort = new(Namespaced(nameof(OpenCodeServerPort)), "OpenCode server port", "OpenCode server port", "4096");
    public string JiraAPIkey => _jiraAPIkey.Value;

    public string JiraBaseUrl => _jiraBaseUrl.Value;

    public string JiraEmail => _jiraEmail.Value;

    public string OpenCodeAgent => _openCodeAgent.Value;

    public string OpenCodeServerHost => _openCodeServerHost.Value;

    public string OpenCodeServerPort => _openCodeServerPort.Value;

    private static string SettingsJsonPath()
    {
        var directory = Utilities.BaseSettingsPath("Microsoft.CmdPal");
        Directory.CreateDirectory(directory);

        // now, the state is just next to the exe
        return Path.Combine(directory, "settings.json");
    }

    public SettingsManager()
    {
        FilePath = SettingsJsonPath();

        Settings.Add(_jiraAPIkey);
        Settings.Add(_jiraBaseUrl);
        Settings.Add(_jiraEmail);

        Settings.Add(_openCodeAgent);
        Settings.Add(_openCodeServerHost);
        Settings.Add(_openCodeServerPort);

        // Load settings from file upon initialization
        LoadSettings();

        Settings.SettingsChanged += (_, _) => SaveSettings();
    }
}
