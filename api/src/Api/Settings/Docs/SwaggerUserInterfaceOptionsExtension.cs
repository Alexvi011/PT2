// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Api.Settings.Docs;

internal sealed class SwaggerUserInterfaceOptionsExtension(
    IOptions<SwaggerSetup> options,
    IServiceProvider serviceProvider)
    : IConfigureOptions<SwaggerUIOptions>
{
    private readonly SwaggerSetup _setup = options.Value;

    public void Configure(SwaggerUIOptions options)
    {
        IApiVersionDescriptionProvider provider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (ApiVersionDescription description in provider.ApiVersionDescriptions)
        {
            string apiVersionName = $"{_setup.ProjectName} API RESTful v{description.ApiVersion}";

            options.DocumentTitle = _setup.Description;
            options.RoutePrefix = string.Empty;
            options.ShowExtensions();
            options.SwaggerEndpoint($"./swagger/{description.GroupName}/swagger.json", apiVersionName);
        }
    }
}
