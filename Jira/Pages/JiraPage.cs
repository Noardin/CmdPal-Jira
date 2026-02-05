// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Jira.Helpers;
using Jira.Pages;
using Jira.Services;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System;

namespace Jira;

internal sealed partial class JiraPage : ListPage
{
    private readonly IJiraService _jiraService;
    private readonly IIssueTagFactory _tagFactory;
    private readonly IOpenCodeService _openCodeService;

    public JiraPage(IJiraService jiraService, IIssueTagFactory tagFactory, IOpenCodeService openCodeService)
    {
        _jiraService = jiraService;
        _tagFactory = tagFactory ?? throw new ArgumentNullException(nameof(tagFactory));
        _openCodeService = openCodeService ?? throw new ArgumentNullException(nameof(openCodeService));
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        Title = "Jira";
        Name = "Open";
    }

    public override IListItem[] GetItems()
    {
        return [
            new ListItem(new AllProjectsPage(_jiraService)) { Title = "All projects" },
            new ListItem(new MyIssuesPage(_jiraService, _tagFactory, _openCodeService)) {Title = "My tickets"}
        ];
    }
}
