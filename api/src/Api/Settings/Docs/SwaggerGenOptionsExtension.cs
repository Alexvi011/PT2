// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Settings.Docs;

internal sealed class SwaggerGenOptionsExtension(
    IOptions<SwaggerSetup> options,
    IServiceProvider serviceProvider)
    : IConfigureOptions<SwaggerGenOptions>
{
    private readonly SwaggerSetup _setup = options.Value;

    private const string BearerScheme = "Bearer";

    public void Configure(SwaggerGenOptions options)
    {
        IApiVersionDescriptionProvider provider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        OpenApiSecurityScheme securityDefinition = GetSecurityDefinition();

        OpenApiSecurityRequirement securityRequirement = GetSecurityRequirement();

        options.AddSecurityDefinition(BearerScheme, securityDefinition);

        options.AddSecurityRequirement(securityRequirement);

        options.EnableAnnotations();

        options.OperationFilter<SwaggerVersionDeprecatedFilter>();

        foreach (ApiVersionDescription description in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = _setup.ProjectName,
                Description = _setup.Description,
            });
        }
    }

    private static OpenApiSecurityScheme GetSecurityDefinition()
    {
        OpenApiReference openApiReference = new() { Type = ReferenceType.SecurityScheme, Id = BearerScheme };

        return new OpenApiSecurityScheme
        {

            Name = "Authentication",
            Description = $"Por favor, ingrese '{BearerScheme}' seguido de un espacio y su token JWT",
            Scheme = BearerScheme,
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Reference = openApiReference,
        };
    }

    private static OpenApiSecurityRequirement GetSecurityRequirement()
    {
        OpenApiSecurityScheme securityRequirementScheme = GetSecurityDefinition();

        return new OpenApiSecurityRequirement { { securityRequirementScheme, [] } };
    }
}
