// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Jira.Pages;
using Jira.Services;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;

namespace Jira;

internal sealed partial class JiraPage : ListPage
{
    private readonly IJiraService _jiraService;
    private readonly IJiraPageFactory _jiraPageFactory;

    public JiraPage(IJiraService jiraService, IJiraPageFactory jiraPageFactory)
    {
        _jiraService = jiraService;
        _jiraPageFactory = jiraPageFactory ?? throw new ArgumentNullException(nameof(jiraPageFactory));
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Jira";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        return [
            new ListItem(new AllProjectsPage(_jiraService)) { Title = "All projects" },
            new ListItem(_jiraPageFactory.CreateMyIssuesPage()) {Title = "My tickets"}
        ];
    }
}
