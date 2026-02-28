// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using Jira.Helpers;
using Jira.Pages;
using Jira.Services;
using Jira.Services.Exceptions;
using Microsoft.CommandPalette.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Jira;

[Guid("c9ce2bb6-4423-47c6-a2fe-160c569f1b4e")]
public sealed partial class Jira : IExtension, IDisposable
{
    private readonly ManualResetEvent _extensionDisposedEvent;

    private readonly ServiceProvider _serviceProvider;
    private readonly JiraCommandsProvider _provider;

    public Jira(ManualResetEvent extensionDisposedEvent)
    {
        _extensionDisposedEvent = extensionDisposedEvent;
        _serviceProvider = new ServiceCollection()
            .AddJiraApi()
            .BuildServiceProvider();

        var openCodeRuntime = _serviceProvider.GetRequiredService<IOpenCodeRuntimeService>();
        openCodeRuntime.Initialize();

        _provider = new JiraCommandsProvider(
            _serviceProvider.GetRequiredService<SettingsManager>(),
            _serviceProvider.GetRequiredService<IJiraPageFactory>());
    }

    public object? GetProvider(ProviderType providerType)
    {
        return providerType switch
        {
            ProviderType.Commands => _provider,
            _ => null,
        };
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
        _extensionDisposedEvent.Set();
    }
}
