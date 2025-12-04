// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Providers;
using EmailNotification.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;

namespace EmailNotification;

public static class DependencyInjection
{
    public static IServiceCollection AddEmailNotificationJob(this IServiceCollection serviceCollection) =>
        serviceCollection
            .JobSetUp()
            .JobConfiguration();

    private static IServiceCollection JobSetUp(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddOptions<EmailNotificationJobSetup>()
            .BindConfiguration(nameof(EmailNotificationJobSetup))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        serviceCollection.AddTransient<IEmailProvider, EmailProvider>();

        return serviceCollection;
    }

    private static IServiceCollection JobConfiguration(this IServiceCollection serviceCollection)
    {
        EmailNotificationJobSetup setup = serviceCollection
            .BuildServiceProvider()
            .GetRequiredService<IOptions<EmailNotificationJobSetup>>()
            .Value;

        serviceCollection.AddQuartz(configurator =>
        {
            JobKey jobKey = new(setup.JobName, setup.Key);

            configurator.AddJob<JobExecution>(builder =>
                builder
                    .WithIdentity(jobKey)
                    .WithDescription(setup.Description)
                    .StoreDurably()
                    .Build()
            );

            configurator.AddJobListener<LoggingJobListener>();
        });

        serviceCollection.AddQuartzHostedService(configure =>
        {
            configure.AwaitApplicationStarted = true;
            configure.WaitForJobsToComplete = true;
        });

        return serviceCollection;
    }
}
