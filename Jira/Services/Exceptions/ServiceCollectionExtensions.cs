using System;
using Jira.Items;
using Jira.Helpers;
using Jira.Pages;
using Jira.Services.Mappers;
using Microsoft.Extensions.DependencyInjection;
using Jira.Services.ApiClients;
using Jira.Services.Models;

namespace Jira.Services.Exceptions;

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
        services.AddSingleton<IJiraIssueApprovalEvaluator, JiraIssueApprovalEvaluator>();
        services.AddSingleton<IAdfDescriptionRenderer, JiraAdfDescriptionRenderer>();
        services.AddSingleton<IJiraIssueBrowseUrlBuilder, JiraIssueBrowseUrlBuilder>();
        services.AddSingleton<IJiraDtoMapper, JiraDtoMapper>();
        services.AddSingleton<IJiraService, JiraService>();
        services.AddSingleton<IJiraIssueItemFactory, JiraIssueItemFactory>();
        services.AddSingleton<IJiraPageFactory, JiraPageFactory>();
        services.AddTransient<JiraAuthHandler>();
        services.AddHttpClient<IJiraApiClient, JiraApiClient>()
            .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(30))
            .AddHttpMessageHandler<JiraAuthHandler>();


        services.AddHttpClient<IOpenCodeApiClient, OpenCodeApiClient>()
            .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(30));
        services.AddSingleton<IOpenCodeRuntimeService, OpenCodeRuntimeService>();
        services.AddSingleton<IOpenCodeService, OpenCodeService>();

        return services;
    }
}
