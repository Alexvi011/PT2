// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Api.Settings.Docs;
using Api.Settings.Health;
using Api.Settings.RateLimit;
using Api.Settings.Version;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Api;

internal static class DependencyInjection
{
    #region environment names

    public const string EnvironmentDevelopmentName = "Development";

    public const string EnvironmentQualityName = "Staging";

    public const string EnvironmentProductionName = "Production";

    #endregion

    #region environment paths

    public const string EnvironmentGlobalPath = "appsettings.json";

    public const string EnvironmentDebugPath = "appsettings.debug.json";

    public const string EnvironmentDevelopmentPath = "appsettings.development.json";

    public const string EnvironmentQualityPath = "appsettings.quality.json";

    public const string EnvironmentProductionPath = "appsettings.production.json";

    #endregion

    public static IServiceCollection AddApi(this IServiceCollection serviceCollection) =>
        serviceCollection
            .SettingsSetup()
            .DocumentationSetup()
            .HealthSetup()
            .RateLimiterSetup()
            .ApiVersioningSetup();

    private static IServiceCollection SettingsSetup(this IServiceCollection serviceCollection)
    {
        const string corsSetupPath = nameof(CorsSetup);

        serviceCollection
            .AddOptions<CorsSetup>()
            .BindConfiguration(corsSetupPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        const string hostSetup = nameof(HostSetup);

        serviceCollection
            .AddOptions<HostSetup>()
            .BindConfiguration(hostSetup)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        const string swaggerSetupPath = nameof(SwaggerSetup);

        serviceCollection
            .AddOptions<SwaggerSetup>()
            .BindConfiguration(swaggerSetupPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        const string rateLimiterSetupPath = nameof(RateLimiterSetup);

        serviceCollection
            .AddOptions<RateLimiterSetup>()
            .BindConfiguration(rateLimiterSetupPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return serviceCollection;
    }

    private static IServiceCollection DocumentationSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddSingleton<IConfigureOptions<SwaggerGenOptions>, SwaggerGenOptionsExtension>()
            .AddSingleton<IConfigureOptions<SwaggerUIOptions>, SwaggerUserInterfaceOptionsExtension>();

        serviceCollection.AddSwaggerGen();

        return serviceCollection;
    }

    private static IServiceCollection HealthSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IConfigureOptions<CorsOptions>, CorsOptionsExtension>();
        serviceCollection.AddSingleton<IConfigureOptions<ProblemDetailsOptions>, ProblemDetailsOptionsExtension>();

        serviceCollection.AddCors();

        serviceCollection.AddAntiforgery();

        serviceCollection.AddExceptionHandler<GlobalExceptionHandler>();
        serviceCollection.AddProblemDetails();

        serviceCollection.AddHealthChecks()
            .AddCheck<EnvironmentHealthCheck>("Environment Health Check", HealthStatus.Unhealthy);

        return serviceCollection;
    }

    private static IServiceCollection RateLimiterSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IRateLimiterPolicyExtension, FixedByIpPolicy>();
        serviceCollection.AddSingleton<IRateLimiterPolicyExtension, FixedByUserPolicy>();

        serviceCollection
            .AddSingleton<IConfigureOptions<RateLimiterOptions>, RateLimiterOptionsExtension>();

        serviceCollection.AddRateLimiter();

        return serviceCollection;
    }

    private static IServiceCollection ApiVersioningSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddSingleton<IConfigureOptions<ApiVersioningOptions>, ApiVersioningOptionsExtension>()
            .AddSingleton<IConfigureOptions<ApiExplorerOptions>, ApiExplorerOptionsExtension>();

        serviceCollection
            .AddApiVersioning()
            .AddApiExplorer();

        return serviceCollection;
    }

    public static WebApplication UseDocumentation(this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI();

        app.MapOpenApi();

        return app;
    }

    public static WebApplication UseHealth(this WebApplication app)
    {
        app.UseCors();

        app.UseExceptionHandler("/error", createScopeForErrors: true);

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        return app;
    }
}
