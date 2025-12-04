// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Application.Abstractions.Messaging;
using Application.Abstractions.Providers;
using Infrastructure.Implementations.Auth;
using Infrastructure.Implementations.Messaging;
using Infrastructure.Implementations.Messaging.EmailNotification;
using Infrastructure.Implementations.Messaging.Reporting;
using Infrastructure.Implementations.Messaging.UploadMultimedia;
using Infrastructure.Implementations.Providers;
using Infrastructure.Settings;
using Infrastructure.Settings.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection) =>
        serviceCollection
            .SettingsSetup()
            .AuthSetup()
            .MessagingSetup()
            .ProvidersSetup();

    private static IServiceCollection SettingsSetup(this IServiceCollection serviceCollection)
    {
        const string jwtBearerSetup = nameof(JwtBearerSetup);

        serviceCollection
            .AddOptions<JwtBearerSetup>()
            .BindConfiguration(jwtBearerSetup)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        const string ldapSetupPath = nameof(LdapSetup);

        serviceCollection
            .AddOptions<LdapSetup>()
            .BindConfiguration(ldapSetupPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        const string jobSetupPath = nameof(JobSetup);

        serviceCollection
            .AddOptions<JobSetup>()
            .BindConfiguration(jobSetupPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return serviceCollection;
    }

    private static IServiceCollection AuthSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IAuthentication, Authentication>();

        serviceCollection.AddScoped<IAuthorization, Authorization>();

        serviceCollection
            .AddSingleton<IConfigureOptions<AuthenticationOptions>, AuthenticationOptionsExtension>()
            .AddSingleton<IConfigureOptions<JwtBearerOptions>, JwtBearerOptionsExtension>();

        serviceCollection.AddHttpContextAccessor();

        serviceCollection
            .AddAuthentication()
            .AddJwtBearer();

        serviceCollection.AddFeatureManagement();

        return serviceCollection;
    }

    private static IServiceCollection MessagingSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<MessengerBus>();

        serviceCollection.AddScoped<IUploadMultimediaMessage, UploadMultimediaMessage>();

        serviceCollection.AddScoped<IEmailNotificationMessage, EmailNotificationMessage>();

        serviceCollection.AddScoped<IReportingMessage, ReportingMessage>();

        return serviceCollection;
    }

    private static IServiceCollection ProvidersSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IDateProvider, DateProvider>();

        serviceCollection.AddSingleton<IToolProvider, ToolProvider>();

        serviceCollection.AddScoped<IJwtBearerProvider, JwtBearerProvider>();

        serviceCollection.AddTransient<ILdapProvider, LdapProvider>();

        return serviceCollection;
    }

    public static WebApplication UseInfrastructure(this WebApplication app)
    {
        app.UseMiddleware<JwtBearerValidationMiddleware>();

        app.UseAuthentication();

        return app;
    }
}
