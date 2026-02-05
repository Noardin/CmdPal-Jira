using System;
using Jira.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace Jira.Services;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddJiraApi(this IServiceCollection services)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        services.AddSingleton<SettingsManager>();
        services.AddSingleton<ISettingsOptions>(sp => sp.GetRequiredService<SettingsManager>());
        services.AddSingleton<IIssueTagFactory, IssueTagFactory>();
        services.AddTransient<JiraAuthHandler>();
        services.AddHttpClient<IJiraApiClient, JiraApiClient>()
            .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(30))
            .AddHttpMessageHandler<JiraAuthHandler>();

        services.AddSingleton<IJiraService, JiraService>();

        services.AddHttpClient<IOpenCodeApiClient, OpenCodeApiClient>()
            .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(30));
        services.AddSingleton<IOpenCodeService, OpenCodeService>();

        return services;
    }
}
