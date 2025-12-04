// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Api;
using Application;
using EmailNotification;
using Infrastructure;
using Persistence;
using Serilog;
using UploadMultimedia;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string environmentPath = builder.Environment.EnvironmentName switch
{
    Api.DependencyInjection.EnvironmentDevelopmentName => Api.DependencyInjection.EnvironmentDevelopmentPath,
    Api.DependencyInjection.EnvironmentQualityName => Api.DependencyInjection.EnvironmentQualityPath,
    Api.DependencyInjection.EnvironmentProductionName => Api.DependencyInjection.EnvironmentProductionPath,
    _ => Api.DependencyInjection.EnvironmentDebugPath
};

builder.Configuration.AddJsonFile(Api.DependencyInjection.EnvironmentGlobalPath, false, true);

builder.Configuration.AddJsonFile(environmentPath, false, true);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services
    .AddApplication()
    .AddPersistence()
    .AddInfrastructure()
    .AddApi();

builder.Services
    .AddEmailNotificationJob()
    .AddMultimediaJob();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddApplicationPart(Presentation.AssemblyReference.Assembly);

WebApplication app = builder.Build();

if (!app.Environment.IsProduction())
{
    app.UseDocumentation();
}

app.UseSerilogRequestLogging();

app.UseHsts();

app.UseRateLimiter();

app.UseHttpsRedirection();

app.UseRouting();

app.UseInfrastructure();

app.UseAntiforgery();

app.UseHealth();

app.MapControllers();

await app.RunAsync();
