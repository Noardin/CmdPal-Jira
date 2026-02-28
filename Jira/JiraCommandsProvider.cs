// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Jira.Helpers;
using Jira.Pages;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira;

internal sealed partial class JiraCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;
    private readonly SettingsManager _settingsManager;

    public JiraCommandsProvider(SettingsManager settingsManager, IJiraPageFactory jiraPageFactory)
    {
        ArgumentNullException.ThrowIfNull(settingsManager);
        ArgumentNullException.ThrowIfNull(jiraPageFactory);

        _settingsManager = settingsManager;
        DisplayName = "Jira";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(jiraPageFactory.CreateJiraPage()) { Title = DisplayName },
            new CommandItem(jiraPageFactory.CreateMyIssuesPage()) { Title = "My Issues"},
            new CommandItem(jiraPageFactory.CreatePendingReleaseIssuesPage()) { Title = "Pending releases"}
        ];

        Settings = _settingsManager.Settings;
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
