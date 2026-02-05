// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Jira.Helpers;
using Jira.Pages;
using Jira.Services;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Jira;

internal partial class JiraCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;
    private readonly SettingsManager _settingsManager;

    public JiraCommandsProvider(IJiraService jiraService, IIssueTagFactory tagFactory, SettingsManager settingsManager, IOpenCodeService openCodeService)
    {
        ArgumentNullException.ThrowIfNull(jiraService);
        ArgumentNullException.ThrowIfNull(tagFactory);
        ArgumentNullException.ThrowIfNull(settingsManager);
        ArgumentNullException.ThrowIfNull(openCodeService);

        _settingsManager = settingsManager;
        DisplayName = "Jira";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new JiraPage(jiraService, tagFactory, openCodeService)) { Title = DisplayName },
            new CommandItem(new MyIssuesPage(jiraService, tagFactory, openCodeService)) { Title = "My Issues"},
        ];

        Settings = _settingsManager.Settings;
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
